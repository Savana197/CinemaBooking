using System.Text;
using CinemaBooking.Application.DTO;
using CinemaBooking.Application.Exceptions;
using CinemaBooking.Application.RepositoryContracts;
using CinemaBooking.Application.ServiceContracts;
using CinemaBooking.Domain.Entities;
using FluentValidation;
using FluentValidation.Results;

namespace CinemaBooking.Application.Services;

public class HallService : IHallService
{
    private readonly ISeatTypeRepository _seatTypeRepository;
    private readonly IHallRepository _hallRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<HallAddRequest> _hallAddValidator;
    private readonly IValidator<HallUpdateNameRequest> _hallUpdateNameValidator;
    private readonly ICinemaRepository _cinemaRepository;

    public HallService(IHallRepository hallRepository,
        ISeatTypeRepository seatTypeRepository, 
        IUnitOfWork unitOfWork, IValidator<HallAddRequest> hallAddValidator,
        ICinemaRepository cinemaRepository, IValidator<HallUpdateNameRequest> hallUpdateNameValidator)
    {
        _seatTypeRepository = seatTypeRepository;
        _hallRepository = hallRepository;
        _unitOfWork = unitOfWork;
        _hallAddValidator = hallAddValidator;
        _cinemaRepository = cinemaRepository;
        _hallUpdateNameValidator = hallUpdateNameValidator;
    }
    public async Task<HallResponse> AddHall(HallAddRequest request, CancellationToken cancellationToken = default)
    {
        await _hallAddValidator.ValidateAndThrowAsync(request, cancellationToken);

        Cinema cinema = await _cinemaRepository.GetCinemaById(request.CinemaId, cancellationToken) ?? throw new NotFoundException($"Cinema with id = {request.CinemaId} doesn't exit");
        if(!cinema.IsActive) throw new ConflictException($"Cinema with id = {request.CinemaId} is not active");


        bool hallExists = await _hallRepository.HallExists(request.Name.Trim(), request.CinemaId, null, cancellationToken);
        if (hallExists) throw new ConflictException($"{request.Name} hall already exists in cinema with the id = {request.CinemaId}");

        List<SeatType> seatTypes = await GetAllSeatTypes(cancellationToken);
        Dictionary<string, SeatType> seatTypeDict = seatTypes.ToDictionary(x => x.Code);

        List<ValidationFailure> errors = new();
        Hall addedHall = new(){CinemaId = request.CinemaId, Name = request.Name.Trim(), GridRows = request.GridRows, GridColumns = request.GridColumns};
        int rowNumber = 0;
        for (int row = 0; row < request.Rows.Count; row++)
        {
            int currentWidth = 0;
            int seatInRow = 1;
            bool rowExists = false;
            for (int seat = 0; seat < request.Rows[row].Count; seat++)
            {
                string? seatCode = request.Rows[row][seat];
                if (seatCode == null)
                {
                    currentWidth += 4;
                    continue;
                }
                rowExists = true;
                if (!seatTypeDict.ContainsKey(seatCode))
                {
                    errors.Add(new ValidationFailure($"Rows[{row}][{seat}]", $"Unknown seat code \'{seatCode}\'"));
                    continue;
                }
                addedHall.Seats.Add(new Seat() { SeatTypeId = seatTypeDict[seatCode].Id, RowLabel=GetRowLabelFromNumber(rowNumber), Number=seatInRow++, GridRow=row, GridColumn=currentWidth});
                currentWidth += seatTypeDict[seatCode].Width;

            }
            if(rowExists) rowNumber++;
            if (currentWidth > request.GridColumns) errors.Add(new ValidationFailure($"Rows[{row}]", $"Row[{row}] is {currentWidth} units wide, hall allows {request.GridColumns}"));
        }
        if (errors.Count > 0) throw new ValidationException(errors);

        _hallRepository.AddHall(addedHall);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await GetHallById(addedHall.Id, cancellationToken);
    }
    
    public async Task<HallSummaryResponse> UpdateHallName(int id, HallUpdateNameRequest request, CancellationToken cancellationToken = default)
    {
        await _hallUpdateNameValidator.ValidateAndThrowAsync(request, cancellationToken);

        Hall hall = await _hallRepository.GetHallWithoutSeats(id, cancellationToken) ?? throw new NotFoundException($"Hall with id={id} doesn't exist");

        bool exists = await _hallRepository.HallExists(request.Name.Trim(), hall.CinemaId, hall.Id, cancellationToken);
        if(exists) throw new ConflictException($"Hall named '{request.Name}' already exists in cinema with id={hall.CinemaId}");
        hall.Name = request.Name.Trim();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return hall.ToHallSummaryResponse();
    }
    public async Task<HallResponse> GetHallById(int id, CancellationToken cancellationToken = default)
    {
        Hall response = await _hallRepository.GetHallById(id, cancellationToken) ?? throw new NotFoundException($"Hall with id = {id} doesn't exist");
        return response.ToHallResponse();
    }
    public async Task ActivateHall(int id, CancellationToken cancellationToken)
    {
        Hall hall = await _hallRepository.GetHallWithoutSeats(id, cancellationToken) ?? throw new NotFoundException($"Hall with id = {id} doesn't exist");
        Cinema cinema = await _cinemaRepository.GetCinemaById(hall.CinemaId, cancellationToken) ?? throw new NotFoundException($"Cinema for hall with id = {id} doesn't exist");
        if(!cinema.IsActive) throw new ConflictException($"Cinema for hall with id = {id} is not active");
        hall.IsActive = true;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeactivateHall(int id, CancellationToken cancellationToken)
    {
        Hall hall = await _hallRepository.GetHallWithoutSeats(id, cancellationToken) ?? throw new NotFoundException($"Hall with id = {id} doesn't exist");
        hall.IsActive = false;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }


    private Task<List<SeatType>> GetAllSeatTypes(CancellationToken cancellationToken = default)
    {
        return _seatTypeRepository.GetAllSeatTypes(cancellationToken);

    }
    public async Task<List<HallSummaryResponse>> GetAllHalls(int cinemaId, bool includeInactive, CancellationToken cancellationToken = default)
    {
        Cinema cinema = await _cinemaRepository.GetCinemaById(cinemaId, cancellationToken) ?? throw new NotFoundException($"Cinema with id = {cinemaId} doesn't exist");
        List<Hall> halls = await _hallRepository.GetAllHalls(cinemaId, includeInactive, cancellationToken);
        return halls.Select(h => h.ToHallSummaryResponse()).ToList();
    }
    private static string GetRowLabelFromNumber(int number)
{
    const int letters = 25;             
    var result = new StringBuilder();
    int n = number + 1;                 

    while (n > 0)
    {
        n--;
        int position = n % letters;
        char letter = position < 8 ? (char)('A' + position) : (char)('A' + position + 1);
        result.Insert(0, letter);       
        n /= letters;
    }

    return result.ToString();
}

    
}
