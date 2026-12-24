using EduRideCode.BL.Logging;
using EduRideCode.Models;

namespace EduRideCode.BL
{
    public class ETACalculator
    {
   
        private readonly IAppLogger _logger;

        public ETACalculator(IAppLogger logger)
        {
            _logger = logger;
            _logger.Information("ETACalculator Service Initialized");
        }
        public int CalculateETA(int distanceInKm, int averageSpeedKmh)
        {
            if (distanceInKm <= 0)
            {
                _logger.Warning("Distance cannot be zero or negative: " + distanceInKm);
                return 0;
            }

            if (averageSpeedKmh <= 0)
            {
                _logger.Warning("Speed cannot be zero or negative: " + averageSpeedKmh);
                return 0;
            }

            int etaMinutes = (int)Math.Round(((double)distanceInKm / averageSpeedKmh) * 60);

            _logger.Debug("ETA calculated: " + distanceInKm + "km at " + averageSpeedKmh + "km/h = " + etaMinutes + " minutes");

            return etaMinutes;
        }
        public int CalculateETAWithTraffic(int distanceInKm, int averageSpeedKmh, double trafficFactor)
        {
            int baseETA = CalculateETA(distanceInKm, averageSpeedKmh);

            if (trafficFactor <= 0)
            {
                trafficFactor = 1.0;
            }

            int etaWithTraffic = (int)((double)baseETA * trafficFactor);

            _logger.Debug("ETA with traffic factor " + trafficFactor + ": " + etaWithTraffic + " minutes");

            return etaWithTraffic;
        }
        public int CalculateETAFromStop(string currentStop, string destinationStop, int distanceBetweenStops, int averageSpeed)
        {
            if (string.IsNullOrEmpty(currentStop))
            {
                _logger.Warning("Current stop is empty");
                return 0;
            }

            if (string.IsNullOrEmpty(destinationStop))
            {
                _logger.Warning("Destination stop is empty");
                return 0;
            }

            _logger.Information("Calculating ETA from " + currentStop + " to " + destinationStop);

            return CalculateETA(distanceBetweenStops, averageSpeed);
        }
        public int CalculateTripETA(Trip trip, string destinationStop)
        {
            if (trip == null)
            {
                _logger.Warning("Trip is null");
                return 0;
            }

            if (string.IsNullOrEmpty(destinationStop))
            {
                _logger.Warning("Destination stop is empty");
                return 0;
            }

            int currentSpeed = 30;
            if (trip.Speed > 0)
            {
                currentSpeed = trip.Speed;
            }

            int distanceToDestination = GetDistanceToStop(destinationStop);

            _logger.Information("Trip " + trip.TripId + " ETA calculation: Distance=" + distanceToDestination + "km, Speed=" + currentSpeed + "km/h");

            return CalculateETA(distanceToDestination, currentSpeed);
        }
        public DateTime GetEstimatedArrivalTime(int etaMinutes)
        {
            DateTime arrivalTime = DateTime.Now.AddMinutes((double)etaMinutes);
            _logger.Debug("Current time: " + DateTime.Now.ToString() + ", Estimated arrival: " + arrivalTime.ToString());
            return arrivalTime;
        }
        public string GetFormattedETA(int etaMinutes)
        {
            if (etaMinutes <= 0)
            {
                return "Arriving now";
            }

            if (etaMinutes < 60)
            {
                return etaMinutes + " minutes";
            }

            int hours = etaMinutes / 60;
            int minutes = etaMinutes % 60;

            if (minutes == 0)
            {
                if (hours == 1)
                {
                    return "1 hour";
                }
                else
                {
                    return hours + " hours";
                }
            }

            if (hours == 1)
            {
                return "1 hour " + minutes + " minutes";
            }
            else
            {
                return hours + " hours " + minutes + " minutes";
            }
        }
        public int CalculateETAWithTimeOfDay(int distanceInKm, int averageSpeedKmh, DateTime currentTime)
        {
            double trafficFactor = GetTrafficFactorByTime(currentTime);

            _logger.Debug("Time: " + currentTime.ToString("HH:mm") + ", Traffic factor: " + trafficFactor);

            return CalculateETAWithTraffic(distanceInKm, averageSpeedKmh, trafficFactor);
        }
        private double GetTrafficFactorByTime(DateTime time)
        {
            int hour = time.Hour;

            if (hour >= 7 && hour <= 9)
            {
                return 1.5;
            }

            if (hour >= 16 && hour <= 19)
            {
                return 1.5;
            }

            if (hour >= 23 || hour <= 5)
            {
                return 0.8;
            }

            return 1.0;
        }
        private int GetDistanceToStop(string stopName)
        {
            _logger.Debug("Getting distance to stop: " + stopName);

            string lowerName = stopName.ToLower();

            if (lowerName.Contains("main"))
            {
                return 3;
            }
            if (lowerName.Contains("north"))
            {
                return 5;
            }
            if (lowerName.Contains("south"))
            {
                return 4;
            }

            return 5;
        }

        public int GetAverageSpeedForRoute(int routeId)
        {
            _logger.Debug("Getting average speed for route: " + routeId);

            if (routeId == 1)
            {
                return 35;
            }
            if (routeId == 2)
            {
                return 30;
            }
            if (routeId == 3)
            {
                return 25;
            }

            return 30;
        }
        public void UpdateTripETA(Trip trip, int newLatitude, int newLongitude)
        {
            if (trip == null)
            {
                _logger.Warning("Cannot update ETA: Trip is null");
                return;
            }

            trip.CurrentLatitude = newLatitude;
            trip.CurrentLongitude = newLongitude;

            int newETA = CalculateTripETA(trip, trip.NextStop);
            trip.ETAMinutes = newETA;

            _logger.Information("Trip " + trip.TripId + " ETA updated to " + newETA + " minutes");
        }
        public bool IsBusLate(int scheduledETA, int actualETA)
        {
            bool isLate = actualETA > scheduledETA;

            if (isLate)
            {
                int lateMinutes = actualETA - scheduledETA;
                _logger.Warning("Bus is late by " + lateMinutes + " minutes");
            }

            return isLate;
        }
        public string GetETAStatusMessage(int etaMinutes)
        {
            if (etaMinutes <= 0)
            {
                return "Arriving now";
            }

            if (etaMinutes <= 5)
            {
                return "Arriving very soon";
            }

            if (etaMinutes <= 15)
            {
                return "Arriving in " + etaMinutes + " minutes";
            }

            if (etaMinutes <= 30)
            {
                return "Arriving in about half an hour";
            }

            return "Arriving in " + GetFormattedETA(etaMinutes);
        }
    }
}
