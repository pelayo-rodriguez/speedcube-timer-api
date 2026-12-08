using SpeedCubeTimerAPI.Contracts.Cube;
using SpeedCubeTimerAPI.Contracts.Enums;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Enums;

namespace SpeedCubeTimerAPI.Mappings;

public static class ResponseMapping
{
    extension(CubeType cubeType)
    {
        public CubeTypeDto ToDto() => cubeType switch
        {
            CubeType.TwoByTwo => CubeTypeDto.TwoByTwo,
            CubeType.ThreeByThree => CubeTypeDto.ThreeByThree,
            CubeType.FourByFour => CubeTypeDto.FourByFour,
            CubeType.FiveByFive => CubeTypeDto.FiveByFive,
            CubeType.SixBySix => CubeTypeDto.SixBySix,
            CubeType.SevenBySeven => CubeTypeDto.SevenBySeven,
            CubeType.Pyraminx => CubeTypeDto.Pyraminx,
            CubeType.Megaminx => CubeTypeDto.Megaminx,
            CubeType.Clock => CubeTypeDto.Clock,
            CubeType.SquareOne => CubeTypeDto.SquareOne,
            CubeType.Skewb => CubeTypeDto.Skewb,
            CubeType.Other => CubeTypeDto.Other,
            _ => throw new ArgumentOutOfRangeException(nameof(cubeType))
        };
    }

    extension(Cube cube)
    {
        public CubeResponse ToResponse() => new(
            cube.Id,
            cube.Name,
            cube.CubeType.ToDto(),
            cube.CustomType,
            cube.IsStickerless,
            cube.IsMini,
            cube.ColorScheme?.Faces,
            cube.BaseColor?.Color,
            cube.CreatedAt);
    }
}