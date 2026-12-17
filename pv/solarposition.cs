using System;

namespace pv
{
    /// <summary>
    /// Provides stateless analytical solar-position calculations.
    /// </summary>
    public static class SolarPosition
    {
        /// <summary>
        /// Port of pvlib.solarposition._calculate_simple_day_angle.
        /// </summary>
        /// <param name="dayOfYear">day of year [days] (double)</param>
        /// <param name="offset">day-angle offset [days] (int, default: 1)</param>
        /// <returns>Earth orbital day angle [radians] (double)</returns>
        public static double CalcSimpleDayAngleArray(double dayOfYear, int offset = 1)
        {
            return (2.0 * Math.PI / 365.0) * (dayOfYear - offset);
        }

        /// <summary>
        /// Port of pvlib.solarposition._calculate_simple_day_angle.
        /// </summary>
        /// <param name="dayOfYear">day of year [days] (array of double)</param>
        /// <param name="offset">day-angle offset [days] (int, default: 1)</param>
        /// <returns>Earth orbital day angle [radians] (array of double)</returns>
        /// <exception cref="ArgumentNullException">dayOfYear is null.</exception>
        public static double[] CalcSimpleDayAngleArray(double[] dayOfYear, int offset = 1)
        {
            ArgumentNullException.ThrowIfNull(dayOfYear);

            var dayAngle = new double[dayOfYear.Length];
            for (var i = 0; i < dayOfYear.Length; i++)
            {
                dayAngle[i] = CalcSimpleDayAngleArray(dayOfYear[i], offset);
            }

            return dayAngle;
        }

        /// <summary>
        /// Port of pvlib.solarposition.equation_of_time_spencer71.
        /// </summary>
        /// <param name="dayOfYear">day of year [days] (double)</param>
        /// <returns>equation of time [minutes] (double)</returns>
        public static double EquationOfTimeSpencer71(double dayOfYear)
        {
            var dayAngle = CalcSimpleDayAngleArray(dayOfYear);
            return (1440.0 / (2.0 * Math.PI)) * (
                0.0000075
                + 0.001868 * Math.Cos(dayAngle)
                - 0.032077 * Math.Sin(dayAngle)
                - 0.014615 * Math.Cos(2.0 * dayAngle)
                - 0.040849 * Math.Sin(2.0 * dayAngle));
        }

        /// <summary>
        /// Port of pvlib.solarposition.equation_of_time_spencer71.
        /// </summary>
        /// <param name="dayOfYear">day of year [days] (array of double)</param>
        /// <returns>equation of time [minutes] (array of double)</returns>
        /// <exception cref="ArgumentNullException">dayOfYear is null.</exception>
        public static double[] EquationOfTimeSpencer71(double[] dayOfYear)
        {
            ArgumentNullException.ThrowIfNull(dayOfYear);
            var eot = new double[dayOfYear.Length];
            for (var i = 0; i < dayOfYear.Length; i++)
            {
                eot[i] = EquationOfTimeSpencer71(dayOfYear[i]);
            }

            return eot;
        }

        /// <summary>
        /// Port of pvlib.solarposition.equation_of_time_pvcdrom.
        /// </summary>
        /// <param name="dayOfYear">day of year [days] (double)</param>
        /// <returns>equation of time [minutes] (double)</returns>
        public static double EquationOfTimePvCdrom(double dayOfYear)
        {
            var dayAngle = CalcSimpleDayAngleArray(dayOfYear, offset: 81);
            return 9.87 * Math.Sin(2.0 * dayAngle)
                   - 7.53 * Math.Cos(dayAngle)
                   - 1.5 * Math.Sin(dayAngle);
        }

        /// <summary>
        /// Port of pvlib.solarposition.equation_of_time_pvcdrom.
        /// </summary>
        /// <param name="dayOfYear">day of year [days] (array of double)</param>
        /// <returns>equation of time [minutes] (array of double)</returns>
        /// <exception cref="ArgumentNullException">dayOfYear is null.</exception>
        public static double[] EquationOfTimePvCdrom(double[] dayOfYear)
        {
            ArgumentNullException.ThrowIfNull(dayOfYear);
            var eot = new double[dayOfYear.Length];
            for (var i = 0; i < dayOfYear.Length; i++)
            {
                eot[i] = EquationOfTimePvCdrom(dayOfYear[i]);
            }

            return eot;
        }

        /// <summary>
        /// Port of pvlib.solarposition.declination_spencer71.
        /// </summary>
        /// <param name="dayOfYear">day of year [days] (double)</param>
        /// <returns>solar declination [radians] (double)</returns>
        public static double DeclinationSpencer71(double dayOfYear)
        {
            var angle = CalcSimpleDayAngleArray(dayOfYear);
            return 0.006918
                - 0.399912 * Math.Cos(angle)
                + 0.070257 * Math.Sin(angle)
                - 0.006758 * Math.Cos(2.0 * angle)
                + 0.000907 * Math.Sin(2.0 * angle)
                - 0.002697 * Math.Cos(3.0 * angle)
                + 0.00148 * Math.Sin(3.0 * angle);
        }

        /// <summary>
        /// Port of pvlib.solarposition.declination_spencer71.
        /// </summary>
        /// <param name="dayOfYear">day of year [days] (array of double)</param>
        /// <returns>solar declination [radians] (array of double)</returns>
        /// <exception cref="ArgumentNullException">dayOfYear is null.</exception>
        public static double[] DeclinationSpencer71(double[] dayOfYear)
        {
            ArgumentNullException.ThrowIfNull(dayOfYear);
            var declination = new double[dayOfYear.Length];
            for (var i = 0; i < dayOfYear.Length; i++)
            {
                declination[i] = DeclinationSpencer71(dayOfYear[i]);
            }

            return declination;
        }

        /// <summary>
        /// Port of pvlib.solarposition.declination_cooper69.
        /// </summary>
        /// <param name="dayOfYear">day of year [days] (double)</param>
        /// <returns>solar declination [radians] (double)</returns>
        public static double DeclinationCooper69(double dayOfYear)
        {
            var dayAngle = CalcSimpleDayAngleArray(dayOfYear, offset: -284);
            return Math.PI / 180.0 * 23.45 * Math.Sin(dayAngle);
        }

        /// <summary>
        /// Port of pvlib.solarposition.declination_cooper69.
        /// </summary>
        /// <param name="dayOfYear">day of year [days] (array of double)</param>
        /// <returns>solar declination [radians] (array of double)</returns>
        /// <exception cref="ArgumentNullException">dayOfYear is null.</exception>
        public static double[] DeclinationCooper69(double[] dayOfYear)
        {
            ArgumentNullException.ThrowIfNull(dayOfYear);
            var declination = new double[dayOfYear.Length];
            for (var i = 0; i < dayOfYear.Length; i++)
            {
                declination[i] = DeclinationCooper69(dayOfYear[i]);
            }

            return declination;
        }

        /// <summary>
        /// Port of pvlib.solarposition.hour_angle.
        /// </summary>
        /// <param name="location">site coordinates and fixed UTC offset [n/d] (Location)</param>
        /// <param name="time">timezone-aware timestamp [n/d] (DateTimeOffset)</param>
        /// <param name="equationOfTime">equation of time [minutes] (double)</param>
        /// <returns>solar hour angle [degrees] (double)</returns>
        /// <exception cref="ArgumentNullException">location is null.</exception>
        /// <exception cref="ArgumentException">The timestamp offset differs from the location offset.</exception>
        public static double HourAngle(Location location, DateTimeOffset time, double equationOfTime)
        {
            ArgumentNullException.ThrowIfNull(location);
            if (time.Offset != location.UtcOffset)
            {
                throw new ArgumentException(
                    "The timestamp must use the UTC offset specified by location.",
                    nameof(time));
            }

            return 15.0 * (time.TimeOfDay.TotalHours - location.UtcOffset.TotalHours - 12.0)
                + location.Longitude
                + equationOfTime / 4.0;
        }

        /// <summary>
        /// Port of pvlib.solarposition.hour_angle.
        /// </summary>
        /// <param name="location">site coordinates and fixed UTC offset [n/d] (Location)</param>
        /// <param name="times">timezone-aware timestamps [n/d] (array of DateTimeOffset)</param>
        /// <param name="equationOfTime">equation of time [minutes] (array of double)</param>
        /// <returns>solar hour angle [degrees] (array of double)</returns>
        /// <exception cref="ArgumentNullException">An argument is null.</exception>
        /// <exception cref="ArgumentException">A timestamp offset differs from the location offset, or array lengths differ.</exception>
        public static double[] HourAngle(
            Location location,
            DateTimeOffset[] times,
            double[] equationOfTime)
        {
            ArgumentNullException.ThrowIfNull(location);
            ArgumentNullException.ThrowIfNull(times);
            ArgumentNullException.ThrowIfNull(equationOfTime);
            if (times.Length != equationOfTime.Length)
            {
                throw new ArgumentException("Times and equationOfTime must have the same length.");
            }

            var hourAngle = new double[times.Length];
            for (var i = 0; i < times.Length; i++)
            {
                if (times[i].Offset != location.UtcOffset)
                {
                    throw new ArgumentException(
                        "Every timestamp must use the UTC offset specified by location.",
                        nameof(times));
                }

                hourAngle[i] = HourAngle(location, times[i], equationOfTime[i]);
            }

            return hourAngle;
        }

        /// <summary>
        /// Port of pvlib.solarposition.solar_zenith_analytical.
        /// </summary>
        /// <param name="latitude">latitude, positive north of equator [radians] (double)</param>
        /// <param name="hourAngle">solar hour angle [radians] (array of double)</param>
        /// <param name="declination">solar declination [radians] (array of double)</param>
        /// <returns>solar zenith angle [radians] (array of double)</returns>
        /// <exception cref="ArgumentNullException">An array argument is null.</exception>
        /// <exception cref="ArgumentException">Array lengths differ.</exception>
        public static double[] SolarZenithAnalytical(
            double latitude,
            double[] hourAngle,
            double[] declination)
        {
            ArgumentNullException.ThrowIfNull(hourAngle);

            var latitudes = new double[hourAngle.Length];
            Array.Fill(latitudes, latitude);
            return SolarZenithAnalytical(latitudes, hourAngle, declination);
        }

        /// <summary>
        /// Port of pvlib.solarposition.solar_zenith_analytical.
        /// </summary>
        /// <param name="latitude">latitude, positive north of equator [radians] (array of double)</param>
        /// <param name="hourAngle">solar hour angle [radians] (array of double)</param>
        /// <param name="declination">solar declination [radians] (array of double)</param>
        /// <returns>solar zenith angle [radians] (array of double)</returns>
        /// <exception cref="ArgumentNullException">An array argument is null.</exception>
        /// <exception cref="ArgumentException">Array lengths differ.</exception>
        public static double[] SolarZenithAnalytical(
            double[] latitude,
            double[] hourAngle,
            double[] declination)
        {
            ArgumentNullException.ThrowIfNull(latitude);
            ArgumentNullException.ThrowIfNull(hourAngle);
            ArgumentNullException.ThrowIfNull(declination);
            if (latitude.Length != hourAngle.Length || hourAngle.Length != declination.Length)
            {
                throw new ArgumentException("latitude, hourAngle, and declination must have the same length.");
            }

            var zenith = new double[hourAngle.Length];
            for (var i = 0; i < hourAngle.Length; i++)
            {
                zenith[i] = Math.Acos(
                    Math.Cos(declination[i]) * Math.Cos(latitude[i]) * Math.Cos(hourAngle[i])
                    + Math.Sin(declination[i]) * Math.Sin(latitude[i]));
            }

            return zenith;
        }

        /// <summary>
        /// Calculates analytical solar azimuth from spherical trigonometry (Duffie &amp; Beckman).
        /// Port of pvlib.solarposition.solar_azimuth_analytical.
        /// </summary>
        /// <param name="latitude">latitude of location [radians] (array of double)</param>
        /// <param name="hourAngle">hour angle in local solar time [radians] (array of double)</param>
        /// <param name="declination">solar declination [radians] (array of double)</param>
        /// <param name="zenith">solar zenith angle [radians] (array of double)</param>
        /// <returns>solar azimuth angle, east of north [radians] (array of double)</returns>
        /// <exception cref="ArgumentNullException">An array argument is null.</exception>
        /// <exception cref="ArgumentException">Array lengths differ.</exception>
        public static double[] SolarAzimuthAnalytical(
            double[] latitude,
            double[] hourAngle,
            double[] declination,
            double[] zenith)
        {
            ArgumentNullException.ThrowIfNull(latitude);
            ArgumentNullException.ThrowIfNull(hourAngle);
            ArgumentNullException.ThrowIfNull(declination);
            ArgumentNullException.ThrowIfNull(zenith);
            if (latitude.Length != hourAngle.Length
                || latitude.Length != declination.Length
                || latitude.Length != zenith.Length)
            {
                throw new ArgumentException("All input arrays must have the same length.");
            }

            var azimuth = new double[latitude.Length];
            for (var i = 0; i < azimuth.Length; i++)
            {
                azimuth[i] = CalculateSolarAzimuthAnalytical(
                    latitude[i], hourAngle[i], declination[i], zenith[i]);
            }

            return azimuth;
        }

        /// <summary>
        /// Calculates analytical solar azimuth from spherical trigonometry (Duffie &amp; Beckman).
        /// Port of pvlib.solarposition.solar_azimuth_analytical.
        /// </summary>
        /// <param name="latitude">latitude of location [radians] (double)</param>
        /// <param name="hourAngle">hour angle in local solar time [radians] (array of double)</param>
        /// <param name="declination">solar declination [radians] (array of double)</param>
        /// <param name="zenith">solar zenith angle [radians] (array of double)</param>
        /// <returns>solar azimuth angle, east of north [radians] (array of double)</returns>
        /// <exception cref="ArgumentNullException">An array argument is null.</exception>
        /// <exception cref="ArgumentException">Array lengths differ.</exception>
        public static double[] SolarAzimuthAnalytical(
            double latitude,
            double[] hourAngle,
            double[] declination,
            double[] zenith)
        {
            ArgumentNullException.ThrowIfNull(hourAngle);
            ArgumentNullException.ThrowIfNull(declination);
            ArgumentNullException.ThrowIfNull(zenith);
            if (hourAngle.Length != declination.Length
                || hourAngle.Length != zenith.Length)
            {
                throw new ArgumentException("All input arrays must have the same length.");
            }

            var azimuth = new double[hourAngle.Length];
            for (var i = 0; i < azimuth.Length; i++)
            {
                azimuth[i] = CalculateSolarAzimuthAnalytical(
                    latitude, hourAngle[i], declination[i], zenith[i]);
            }

            return azimuth;
        }

        /// <summary>
        /// Calculates analytical solar azimuth for a single set of angles.
        /// </summary>
        /// <param name="latitude">latitude of location [radians] (double)</param>
        /// <param name="hourAngle">hour angle in local solar time [radians] (double)</param>
        /// <param name="declination">solar declination [radians] (double)</param>
        /// <param name="zenith">solar zenith angle [radians] (double)</param>
        /// <returns>solar azimuth angle, east of north [radians] (double)</returns>
        private static double CalculateSolarAzimuthAnalytical(
            double latitude,
            double hourAngle,
            double declination,
            double zenith)
        {
            var numerator = Math.Cos(zenith) * Math.Sin(latitude) - Math.Sin(declination);
            var denominator = Math.Sin(zenith) * Math.Cos(latitude);
            var cosineAzimuth = numerator / denominator;

            if (Math.Abs(denominator) <= 1e-8)
            {
                cosineAzimuth = 1.0;
            }

            if (Math.Abs(cosineAzimuth - 1.0) <= 1e-8)
            {
                cosineAzimuth = 1.0;
            }

            if (Math.Abs(cosineAzimuth + 1.0) <= 1e-8)
            {
                cosineAzimuth = -1.0;
            }

            if (double.IsNaN(hourAngle))
            {
                return double.NaN;
            }

            return Math.Sign(hourAngle) * Math.Acos(cosineAzimuth) + Math.PI;
        }

        /// <summary>
        /// Port of pvlib.solarposition.sun_rise_set_transit_geometric. This method assumes a
        /// circular orbit and a point-source sun, and ignores atmospheric refraction, so errors
        /// are about 10 minutes.
        /// </summary>
        /// <param name="location">site coordinates and fixed UTC offset [n/d] (Location)</param>
        /// <param name="times">timestamps with the local UTC offset of the location [n/d] (array of DateTimeOffset)</param>
        /// <param name="declination">solar declination at times [radians] (array of double)</param>
        /// <param name="equationOfTime">equation of time [minutes] (array of double)</param>
        /// <returns>local sunrise, sunset and transit times [n/d]; sunrise and sunset are null when they do not occur</returns>
        /// <exception cref="ArgumentNullException">An argument is null.</exception>
        /// <exception cref="ArgumentException">Input arrays have different lengths, or a timestamp offset differs from the location offset.</exception>
        public static SunRiseSetTransitResult SunRiseSetTransitGeometric(
            Location location,
            DateTimeOffset[] times,
            double[] declination,
            double[] equationOfTime)
        {
            ArgumentNullException.ThrowIfNull(location);
            ArgumentNullException.ThrowIfNull(times);
            ArgumentNullException.ThrowIfNull(declination);
            ArgumentNullException.ThrowIfNull(equationOfTime);
            if (times.Length != declination.Length || times.Length != equationOfTime.Length)
            {
                throw new ArgumentException(
                    "times, declination, and equationOfTime must have the same length.");
            }

            var latitudeRadians = location.Latitude * Math.PI / 180.0;
            var sunriseAngle = new double[times.Length];
            var sunsetAngle = new double[times.Length];
            var transitAngle = new double[times.Length];
            var eventIndexes = new int[times.Length];
            var eventCount = 0;
            for (var i = 0; i < times.Length; i++)
            {
                if (times[i].Offset != location.UtcOffset)
                {
                    throw new ArgumentException(
                        "Every timestamp must use the UTC offset specified by location.",
                        nameof(times));
                }

                var cosineHourAngle =
                    -Math.Tan(declination[i]) * Math.Tan(latitudeRadians);
                if (cosineHourAngle >= -1.0 && cosineHourAngle <= 1.0)
                {
                    sunsetAngle[eventCount] =
                        Math.Acos(cosineHourAngle) * 180.0 / Math.PI;
                    sunriseAngle[eventCount] = -sunsetAngle[eventCount];
                    eventIndexes[eventCount++] = i;
                }
            }

            var eventTimes = new DateTimeOffset[eventCount];
            var eventEquationOfTime = new double[eventCount];
            for (var i = 0; i < eventCount; i++)
            {
                eventTimes[i] = times[eventIndexes[i]];
                eventEquationOfTime[i] = equationOfTime[eventIndexes[i]];
            }

            var sunriseTimes = LocalTimesFromHoursSinceMidnight(
                eventTimes,
                HourAngleToHours(
                    eventTimes, sunriseAngle[..eventCount], location.Longitude, eventEquationOfTime));
            var sunsetTimes = LocalTimesFromHoursSinceMidnight(
                eventTimes,
                HourAngleToHours(
                    eventTimes, sunsetAngle[..eventCount], location.Longitude, eventEquationOfTime));
            var sunrise = new DateTimeOffset?[times.Length];
            var sunset = new DateTimeOffset?[times.Length];
            for (var i = 0; i < eventCount; i++)
            {
                sunrise[eventIndexes[i]] = sunriseTimes[i];
                sunset[eventIndexes[i]] = sunsetTimes[i];
            }

            return new SunRiseSetTransitResult
            {
                Times = (DateTimeOffset[])times.Clone(),
                Sunrise = sunrise,
                Sunset = sunset,
                Transit = LocalTimesFromHoursSinceMidnight(
                    times, HourAngleToHours(times, transitAngle, location.Longitude, equationOfTime))
            };
        }

        /// <summary>
        /// Converts solar hour angles to hours after local midnight.
        /// </summary>
        /// <param name="times">timestamps with the local UTC offset of the location [n/d] (array of DateTimeOffset)</param>
        /// <param name="hourAngle">solar hour angle [degrees] (array of double)</param>
        /// <param name="longitude">longitude, positive east [degrees] (double)</param>
        /// <param name="equationOfTime">equation of time [minutes] (array of double)</param>
        /// <returns>hours after local midnight [hours] (array of double)</returns>
        /// <exception cref="ArgumentNullException">An array argument is null.</exception>
        /// <exception cref="ArgumentException">Input arrays have different lengths.</exception>
        internal static double[] HourAngleToHours(
            DateTimeOffset[] times,
            double[] hourAngle,
            double longitude,
            double[] equationOfTime)
        {
            ArgumentNullException.ThrowIfNull(times);
            ArgumentNullException.ThrowIfNull(hourAngle);
            ArgumentNullException.ThrowIfNull(equationOfTime);
            if (times.Length != hourAngle.Length || times.Length != equationOfTime.Length)
            {
                throw new ArgumentException(
                    "times, hourAngle, and equationOfTime must have the same length.");
            }

            var hours = new double[times.Length];
            for (var i = 0; i < times.Length; i++)
            {
                hours[i] = (hourAngle[i] - longitude - equationOfTime[i] / 4.0) / 15.0
                            + 12.0 + times[i].Offset.TotalHours;
            }

            return hours;
        }

        /// <summary>
        /// Converts hours after local midnight to local timestamps.
        /// </summary>
        /// <param name="times">timestamps with the local UTC offset of the location [n/d] (array of DateTimeOffset)</param>
        /// <param name="hours">hours after local midnight [hours] (array of double)</param>
        /// <returns>local timestamps [n/d] (array of DateTimeOffset)</returns>
        /// <exception cref="ArgumentNullException">An array argument is null.</exception>
        /// <exception cref="ArgumentException">Input arrays have different lengths.</exception>
        internal static DateTimeOffset[] LocalTimesFromHoursSinceMidnight(
            DateTimeOffset[] times,
            double[] hours)
        {
            ArgumentNullException.ThrowIfNull(times);
            ArgumentNullException.ThrowIfNull(hours);
            if (times.Length != hours.Length)
            {
                throw new ArgumentException("times and hours must have the same length.");
            }

            var localTimes = new DateTimeOffset[times.Length];
            for (var i = 0; i < times.Length; i++)
            {
                var localMidnight = new DateTimeOffset(
                    times[i].Year, times[i].Month, times[i].Day, 0, 0, 0, times[i].Offset);
                localTimes[i] = localMidnight.AddHours(hours[i]);
            }

            return localTimes;
        }

        /// <summary>
        /// Converts local timestamps to hours after their local calendar midnight.
        /// </summary>
        /// <param name="times">timestamps with the local UTC offset of the location [n/d] (array of DateTimeOffset)</param>
        /// <returns>hours after local midnight [hours] (array of double)</returns>
        /// <exception cref="ArgumentNullException">times is null.</exception>
        internal static double[] TimesToHoursAfterLocalMidnight(DateTimeOffset[] times)
        {
            ArgumentNullException.ThrowIfNull(times);

            var hours = new double[times.Length];
            for (var i = 0; i < times.Length; i++)
            {
                hours[i] = times[i].TimeOfDay.TotalHours;
            }

            return hours;
        }

        /// <summary>
        /// Calculates solar position with a native ephemeris calculator ported from
        /// pvlib.solarposition.ephemeris. Accuracy is not guaranteed; the method is based
        /// on informal class materials by Grover Hughes at Sandia National Laboratories (1985)
        /// and is not reliable for dates far from the present.
        /// </summary>
        /// <param name="location">site coordinates and fixed UTC offset [n/d] (Location)</param>
        /// <param name="times">timestamps using the location UTC offset [n/d] (array of DateTimeOffset)</param>
        /// <param name="pressure">ambient pressure [Pa] (double, default: 101325.0)</param>
        /// <param name="temperature">ambient temperature [degrees C] (double, default: 12.0)</param>
        /// <returns>SolarPositionResult: ApparentElevation, Elevation, Azimuth, ApparentZenith, and Zenith [degrees] (array of double); SolarTime [hours] (array of double); EquationOfTime [minutes] (array of double), null. Result type [n/d] (SolarPositionResult).</returns>
        /// <exception cref="ArgumentNullException">location or times is null.</exception>
        /// <exception cref="ArgumentException">A timestamp offset differs from the location offset.</exception>
        public static SolarPositionResult Ephemeris(
            Location location,
            DateTimeOffset[] times,
            double pressure = 101325.0,
            double temperature = 12.0) =>
            EphemerisCore(location, times, pressure, Array.Empty<double>(), false,
                temperature, Array.Empty<double>(), false);

        /// <summary>
        /// Calculates solar position with a native ephemeris calculator ported from
        /// pvlib.solarposition.ephemeris. Accuracy is not guaranteed; the method is based
        /// on informal class materials by Grover Hughes at Sandia National Laboratories (1985)
        /// and is not reliable for dates far from the present.
        /// </summary>
        /// <param name="location">site coordinates and fixed UTC offset [n/d] (Location)</param>
        /// <param name="times">timestamps using the location UTC offset [n/d] (array of DateTimeOffset)</param>
        /// <param name="pressure">ambient pressure [Pa] (array of double)</param>
        /// <param name="temperature">ambient temperature [degrees C] (double, default: 12.0)</param>
        /// <returns>SolarPositionResult: ApparentElevation, Elevation, Azimuth, ApparentZenith, and Zenith [degrees] (array of double); SolarTime [hours] (array of double); EquationOfTime [minutes] (array of double), null. Result type [n/d] (SolarPositionResult).</returns>
        /// <exception cref="ArgumentNullException">location, times, or pressure is null.</exception>
        /// <exception cref="ArgumentException">A timestamp offset differs from the location offset, or pressure does not have one value per timestamp.</exception>
        public static SolarPositionResult Ephemeris(
            Location location,
            DateTimeOffset[] times,
            double[] pressure,
            double temperature = 12.0)
        {
            ArgumentNullException.ThrowIfNull(pressure);
            return EphemerisCore(location, times, 0.0, pressure, true,
                temperature, Array.Empty<double>(), false);
        }

        /// <summary>
        /// Calculates solar position with a native ephemeris calculator ported from
        /// pvlib.solarposition.ephemeris. Accuracy is not guaranteed; the method is based
        /// on informal class materials by Grover Hughes at Sandia National Laboratories (1985)
        /// and is not reliable for dates far from the present.
        /// </summary>
        /// <param name="location">site coordinates and fixed UTC offset [n/d] (Location)</param>
        /// <param name="times">timestamps using the location UTC offset [n/d] (array of DateTimeOffset)</param>
        /// <param name="pressure">ambient pressure [Pa] (double)</param>
        /// <param name="temperature">ambient temperature [degrees C] (array of double)</param>
        /// <returns>SolarPositionResult: ApparentElevation, Elevation, Azimuth, ApparentZenith, and Zenith [degrees] (array of double); SolarTime [hours] (array of double); EquationOfTime [minutes] (array of double), null. Result type [n/d] (SolarPositionResult).</returns>
        /// <exception cref="ArgumentNullException">location, times, or temperature is null.</exception>
        /// <exception cref="ArgumentException">A timestamp offset differs from the location offset, or temperature does not have one value per timestamp.</exception>
        public static SolarPositionResult Ephemeris(
            Location location,
            DateTimeOffset[] times,
            double pressure,
            double[] temperature)
        {
            ArgumentNullException.ThrowIfNull(temperature);
            return EphemerisCore(location, times, pressure, Array.Empty<double>(), false,
                0.0, temperature, true);
        }

        /// <summary>
        /// Calculates solar position with a native ephemeris calculator ported from
        /// pvlib.solarposition.ephemeris. Accuracy is not guaranteed; the method is based
        /// on informal class materials by Grover Hughes at Sandia National Laboratories (1985)
        /// and is not reliable for dates far from the present.
        /// </summary>
        /// <param name="location">site coordinates and fixed UTC offset [n/d] (Location)</param>
        /// <param name="times">timestamps using the location UTC offset [n/d] (array of DateTimeOffset)</param>
        /// <param name="pressure">ambient pressure [Pa] (array of double)</param>
        /// <param name="temperature">ambient temperature [degrees C] (array of double)</param>
        /// <returns>SolarPositionResult: ApparentElevation, Elevation, Azimuth, ApparentZenith, and Zenith [degrees] (array of double); SolarTime [hours] (array of double); EquationOfTime [minutes] (array of double), null. Result type [n/d] (SolarPositionResult).</returns>
        /// <exception cref="ArgumentNullException">location, times, pressure, or temperature is null.</exception>
        /// <exception cref="ArgumentException">A timestamp offset differs from the location offset, or a parameter array does not have one value per timestamp.</exception>
        public static SolarPositionResult Ephemeris(
            Location location,
            DateTimeOffset[] times,
            double[] pressure,
            double[] temperature)
        {
            ArgumentNullException.ThrowIfNull(pressure);
            ArgumentNullException.ThrowIfNull(temperature);
            return EphemerisCore(location, times, 0.0, pressure, true,
                0.0, temperature, true);
        }

        /// <summary>
        /// Ports pvlib.solarposition.ephemeris using UTC instants and aligned optional
        /// pressure and temperature arrays.
        /// </summary>
        /// <param name="location">site coordinates and fixed UTC offset [n/d] (Location)</param>
        /// <param name="times">timestamps using the location UTC offset [n/d] (array of DateTimeOffset)</param>
        /// <param name="pressure">ambient pressure [Pa] (double)</param>
        /// <param name="pressureArray">ambient pressure [Pa] (array of double)</param>
        /// <param name="hasPressureArray">whether pressureArray supplies per-timestamp values [n/d] (bool)</param>
        /// <param name="temperature">ambient temperature [degrees C] (double)</param>
        /// <param name="temperatureArray">ambient temperature [degrees C] (array of double)</param>
        /// <param name="hasTemperatureArray">whether temperatureArray supplies per-timestamp values [n/d] (bool)</param>
        /// <returns>Solar position result: ApparentElevation, Elevation, Azimuth, ApparentZenith, and Zenith [degrees]; SolarTime [hours]; EquationOfTime is null.</returns>
        /// <exception cref="ArgumentNullException">location, times, or a supplied parameter array is null.</exception>
        /// <exception cref="ArgumentException">A timestamp offset differs from the location offset, or a supplied parameter array does not have one value per timestamp.</exception>
        private static SolarPositionResult EphemerisCore(
            Location location,
            DateTimeOffset[] times,
            double pressure,
            double[] pressureArray,
            bool hasPressureArray,
            double temperature,
            double[] temperatureArray,
            bool hasTemperatureArray)
        {
            ArgumentNullException.ThrowIfNull(location);
            ArgumentNullException.ThrowIfNull(times);
            for (var i = 0; i < times.Length; i++)
            {
                if (times[i].Offset != location.UtcOffset)
                {
                    throw new ArgumentException(
                        "Every timestamp must use the UTC offset specified by location.",
                        nameof(times));
                }
            }

            if (hasPressureArray && pressureArray.Length != times.Length)
            {
                throw new ArgumentException("pressure must have one value per timestamp.", nameof(pressureArray));
            }

            if (hasTemperatureArray && temperatureArray.Length != times.Length)
            {
                throw new ArgumentException("temperature must have one value per timestamp.", nameof(temperatureArray));
            }

            var apparentElevation = new double[times.Length];
            var elevation = new double[times.Length];
            var azimuth = new double[times.Length];
            var apparentZenith = new double[times.Length];
            var zenith = new double[times.Length];
            var solarTime = new double[times.Length];
            var latitudeRadians = location.Latitude * Math.PI / 180.0;
            var longitudeForAlgorithm = -location.Longitude;
            const double aberration = 20.0 / 3600.0;
            var meanAnomalies = new double[times.Length];
            var eccentricities = new double[times.Length];
            var eccentricAnomalies = new double[times.Length];

            for (var i = 0; i < times.Length; i++)
            {
                var utc = times[i].UtcDateTime;
                var decimalHour = utc.Hour + utc.Minute / 60.0 + utc.Second / 3600.0
                    + (utc.Ticks % TimeSpan.TicksPerSecond) / (double)TimeSpan.TicksPerHour;
                var yearFrom1900 = utc.Year - 1900.0;
                var yearBegin = 365.0 * yearFrom1900
                    + Math.Floor((yearFrom1900 - 1.0) / 4.0) - 0.5;
                var zeroDate = yearBegin + utc.DayOfYear;
                var epochDate = zeroDate + decimalHour / 24.0;
                var t1 = epochDate / 36525.0;
                meanAnomalies[i] = NumpyModulo(358.47583 + 0.985600267 * epochDate
                    - 0.00015 * t1 * t1 - 3.0e-6 * t1 * t1 * t1, 360.0);
                eccentricities[i] = 0.01675104 - 4.18e-5 * t1 - 1.26e-7 * t1 * t1;
                eccentricAnomalies[i] = meanAnomalies[i];
            }

            var previousEccentricAnomalies = new double[times.Length];
            while (true)
            {
                var needsIteration = false;
                for (var i = 0; i < times.Length; i++)
                {
                    if (Math.Abs(eccentricAnomalies[i] - previousEccentricAnomalies[i]) > 0.0001)
                    {
                        needsIteration = true;
                        break;
                    }
                }

                if (!needsIteration)
                {
                    break;
                }

                for (var i = 0; i < times.Length; i++)
                {
                    previousEccentricAnomalies[i] = eccentricAnomalies[i];
                    eccentricAnomalies[i] = meanAnomalies[i]
                        + eccentricities[i] * 180.0 / Math.PI
                        * Math.Sin(eccentricAnomalies[i] * Math.PI / 180.0);
                }
            }

            for (var i = 0; i < times.Length; i++)
            {
                var utc = times[i].UtcDateTime;
                var year = utc.Year;
                var dayOfYear = utc.DayOfYear;
                var decimalHour = utc.Hour + utc.Minute / 60.0 + utc.Second / 3600.0
                    + (utc.Ticks % TimeSpan.TicksPerSecond) / (double)TimeSpan.TicksPerHour;
                var yearFrom1900 = year - 1900.0;
                var yearBegin = 365.0 * yearFrom1900 + Math.Floor((yearFrom1900 - 1.0) / 4.0) - 0.5;
                var zeroDate = yearBegin + dayOfYear;
                var t = zeroDate / 36525.0;

                var gmst0 = 6.0 / 24.0 + 38.0 / 1440.0
                    + (45.836 + 8640184.542 * t + 0.0929 * t * t) / 86400.0;
                gmst0 = 360.0 * (gmst0 - Math.Floor(gmst0));
                var gmst = NumpyModulo(gmst0 + 360.0 * (1.0027379093 * decimalHour / 24.0), 360.0);
                var localApparentSiderealTime = NumpyModulo(360.0 + gmst - longitudeForAlgorithm, 360.0);

                var epochDate = zeroDate + decimalHour / 24.0;
                var t1 = epochDate / 36525.0;
                var obliquity = (23.452294 - 0.0130125 * t1 - 1.64e-6 * t1 * t1
                    + 5.03e-7 * t1 * t1 * t1) * Math.PI / 180.0;
                var meanLongitudePerigee = 281.22083 + 4.70684e-5 * epochDate
                    + 0.000453 * t1 * t1 + 3.0e-6 * t1 * t1 * t1;
                var eccentricity = eccentricities[i];
                var eccentricAnomaly = eccentricAnomalies[i];

                var trueAnomaly = 2.0 * NumpyModulo(
                    Math.Atan2(Math.Sqrt((1.0 + eccentricity) / (1.0 - eccentricity))
                        * Math.Tan(eccentricAnomaly * Math.PI / 360.0), 1.0) * 180.0 / Math.PI,
                    360.0);
                var eclipticLongitude = NumpyModulo(meanLongitudePerigee + trueAnomaly, 360.0) - aberration;
                var eclipticLongitudeRadians = eclipticLongitude * Math.PI / 180.0;
                var declinationRadians = Math.Asin(Math.Sin(obliquity) * Math.Sin(eclipticLongitudeRadians));
                var rightAscension = Math.Atan2(
                    Math.Cos(obliquity) * Math.Sin(eclipticLongitudeRadians),
                    Math.Cos(eclipticLongitudeRadians)) * 180.0 / Math.PI;
                var hourAngle = localApparentSiderealTime - rightAscension;
                var hourAngleRadians = hourAngle * Math.PI / 180.0;
                hourAngle -= 360.0 * (Math.Abs(hourAngle) > 180.0 ? 1.0 : 0.0);

                var sunAzimuth = Math.Atan2(
                    -Math.Sin(hourAngleRadians),
                    Math.Cos(latitudeRadians) * Math.Tan(declinationRadians)
                    - Math.Sin(latitudeRadians) * Math.Cos(hourAngleRadians)) * 180.0 / Math.PI;
                if (sunAzimuth < 0.0)
                {
                    sunAzimuth += 360.0;
                }

                var sunElevation = Math.Asin(
                    Math.Cos(latitudeRadians) * Math.Cos(declinationRadians) * Math.Cos(hourAngleRadians)
                    + Math.Sin(latitudeRadians) * Math.Sin(declinationRadians)) * 180.0 / Math.PI;
                var tangentElevation = Math.Tan(sunElevation * Math.PI / 180.0);
                var refraction = 0.0;
                if (sunElevation > 5.0 && sunElevation <= 85.0)
                {
                    refraction = 58.1 / tangentElevation - 0.07 / Math.Pow(tangentElevation, 3.0)
                        + 8.6e-5 / Math.Pow(tangentElevation, 5.0);
                }
                else if (sunElevation > -0.575 && sunElevation <= 5.0)
                {
                    refraction = sunElevation * (-518.2 + sunElevation
                        * (103.4 + sunElevation * (-12.79 + sunElevation * 0.711))) + 1735.0;
                }
                else if (sunElevation > -1.0 && sunElevation <= -0.575)
                {
                    refraction = -20.774 / tangentElevation;
                }

                var localPressure = hasPressureArray ? pressureArray[i] : pressure;
                var localTemperature = hasTemperatureArray ? temperatureArray[i] : temperature;
                refraction *= (283.0 / (273.0 + localTemperature))
                    * (localPressure / 101325.0) / 3600.0;
                var apparentSunElevation = sunElevation + refraction;

                elevation[i] = sunElevation;
                apparentElevation[i] = apparentSunElevation;
                azimuth[i] = sunAzimuth;
                zenith[i] = 90.0 - sunElevation;
                apparentZenith[i] = 90.0 - apparentSunElevation;
                solarTime[i] = (180.0 + hourAngle) / 15.0;
            }

            return new SolarPositionResult
            {
                Times = (DateTimeOffset[])times.Clone(),
                ApparentElevation = apparentElevation,
                Elevation = elevation,
                Azimuth = azimuth,
                ApparentZenith = apparentZenith,
                Zenith = zenith,
                SolarTime = solarTime
            };
        }

        /// <summary>
        /// Returns the remainder using NumPy's modulo convention.
        /// </summary>
        /// <param name="value">value to reduce [n/d] (double)</param>
        /// <param name="modulus">positive modulus [n/d] (double)</param>
        /// <returns>remainder in the range from zero up to the modulus [n/d] (double)</returns>
        private static double NumpyModulo(double value, double modulus) =>
            value - Math.Floor(value / modulus) * modulus;
    }
}
