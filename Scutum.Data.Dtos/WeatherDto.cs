namespace Scutum.Data.Dtos;

/// <summary>
/// 经纬度查询得到的当前天气信息（数据源：Open-Meteo）
/// </summary>
public class WeatherDto
{
    /// <summary>经度</summary>
    public double Longitude { get; set; }

    /// <summary>纬度</summary>
    public double Latitude { get; set; }

    /// <summary>观测时间（当地时区）</summary>
    public string Time { get; set; }

    /// <summary>气温（摄氏度）</summary>
    public double? TemperatureC { get; set; }

    /// <summary>当日最高气温（摄氏度，日预报）</summary>
    public double? MaxTemperatureC { get; set; }

    /// <summary>当日最低气温（摄氏度，日预报）</summary>
    public double? MinTemperatureC { get; set; }

    /// <summary>体感温度（摄氏度）</summary>
    public double? ApparentTemperatureC { get; set; }

    /// <summary>相对湿度（%）</summary>
    public int? RelativeHumidity { get; set; }

    /// <summary>WMO 天气代码</summary>
    public int? WeatherCode { get; set; }

    /// <summary>天气状况汇总（晴/多云/阴/雾/各类降水与雷暴等固定词）</summary>
    public string WeatherDescription { get; set; }

    /// <summary>10米风速（km/h）</summary>
    public double? WindSpeedKmh { get; set; }

    /// <summary>风向（度，气象学方位）</summary>
    public int? WindDirectionDeg { get; set; }

    /// <summary>是否白天：1 白天，0 夜间</summary>
    public int? IsDay { get; set; }

    /// <summary>时区名称</summary>
    public string Timezone { get; set; }

    /// <summary>空气质量指数 AQI（优先美国 EPA 指数，缺失时为欧洲 AQI）</summary>
    public int? Aqi { get; set; }

    /// <summary>空气质量等级（优/良/轻度污染/中度污染/重度污染/严重污染）</summary>
    public string AirQualityDescription { get; set; }
}
