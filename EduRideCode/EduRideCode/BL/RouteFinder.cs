using EduRideCode.BL.Logging;
using EduRideCode.Models;
using System;
using System.Collections.Generic;

using BusRoute = EduRideCode.Models.Route;

namespace EduRideCode.BL
{
    public class RouteFinder
    {
        private readonly IAppLogger _logger;

        public RouteFinder(IAppLogger logger)
        {
            _logger = logger;
            _logger.Information("RouteFinder Service Initialized");
        }

        public List<BusRoute> FindRoutes(string startLocation, string endLocation, List<BusRoute> allRoutes)
        {
            _logger.Information("Finding routes from " + startLocation + " to " + endLocation);

            List<BusRoute> matchingRoutes = new List<BusRoute>();

            if (allRoutes == null)
            {
                _logger.Warning("All routes list is null");
                return matchingRoutes;
            }

            for (int i = 0; i < allRoutes.Count; i++)
            {
                BusRoute currentRoute = allRoutes[i];

                bool containsStart = RouteContainsStop(currentRoute, startLocation);
                bool containsEnd = RouteContainsStop(currentRoute, endLocation);

                if (containsStart == true && containsEnd == true)
                {
                    matchingRoutes.Add(currentRoute);
                    _logger.Debug("Found matching route: " + currentRoute.RouteName);
                }
            }

            _logger.Information("Found " + matchingRoutes.Count + " routes");
            return matchingRoutes;
        }

        public bool RouteContainsStop(BusRoute route, string stopName)
        {
            if (route == null)
            {
                return false;
            }

            if (string.IsNullOrEmpty(stopName))
            {
                return false;
            }

            if (route.Stops == null)
            {
                return false;
            }

            for (int i = 0; i < route.Stops.Count; i++)
            {
                RouteStop currentStop = route.Stops[i];

                if (currentStop != null)
                {
                    if (currentStop.Stop != null)
                    {
                        if (currentStop.Stop.StopName == stopName)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public BusRoute GetShortestRoute(List<BusRoute> routes)
        {
            if (routes == null)
            {
                _logger.Warning("Routes list is null");
                return null;
            }

            if (routes.Count == 0)
            {
                _logger.Warning("No routes to evaluate");
                return null;
            }

            BusRoute shortestRoute = routes[0];
            int fewestStops = GetStopCount(shortestRoute);

            for (int i = 1; i < routes.Count; i++)
            {
                BusRoute currentRoute = routes[i];
                int currentStopCount = GetStopCount(currentRoute);

                if (currentStopCount < fewestStops)
                {
                    fewestStops = currentStopCount;
                    shortestRoute = currentRoute;
                }
            }

            _logger.Information("Shortest route has " + fewestStops + " stops");
            return shortestRoute;
        }

        private int GetStopCount(BusRoute route)
        {
            if (route == null)
            {
                return 0;
            }

            if (route.Stops == null)
            {
                return 0;
            }

            return route.Stops.Count;
        }

        public List<BusStop> GetStopsInOrder(BusRoute route)
        {
            List<BusStop> orderedStops = new List<BusStop>();

            if (route == null)
            {
                _logger.Warning("Route is null");
                return orderedStops;
            }

            if (route.Stops == null)
            {
                _logger.Warning("Route has no stops");
                return orderedStops;
            }

            List<RouteStop> sortedStops = new List<RouteStop>();

            for (int i = 0; i < route.Stops.Count; i++)
            {
                sortedStops.Add(route.Stops[i]);
            }

            for (int i = 0; i < sortedStops.Count - 1; i++)
            {
                for (int j = 0; j < sortedStops.Count - i - 1; j++)
                {
                    if (sortedStops[j].StopOrder > sortedStops[j + 1].StopOrder)
                    {
                        RouteStop temp = sortedStops[j];
                        sortedStops[j] = sortedStops[j + 1];
                        sortedStops[j + 1] = temp;
                    }
                }
            }

            for (int i = 0; i < sortedStops.Count; i++)
            {
                if (sortedStops[i].Stop != null)
                {
                    orderedStops.Add(sortedStops[i].Stop);
                }
            }

            _logger.Debug("Retrieved " + orderedStops.Count + " stops in order");
            return orderedStops;
        }

        public List<BusStop> GetNearbyStops(string location, List<BusStop> allStops, int maxDistanceKm)
        {
            List<BusStop> nearbyStops = new List<BusStop>();

            _logger.Information("Finding stops near " + location + " within " + maxDistanceKm + "km");

            if (allStops == null)
            {
                return nearbyStops;
            }

            for (int i = 0; i < allStops.Count; i++)
            {
                BusStop currentStop = allStops[i];
                int estimatedDistance = GetEstimatedDistance(location, currentStop.Location);

                if (estimatedDistance <= maxDistanceKm)
                {
                    nearbyStops.Add(currentStop);
                    _logger.Debug("Found nearby stop: " + currentStop.StopName);
                }
            }

            return nearbyStops;
        }

        public BusRoute MergeRoutes(BusRoute route1, BusRoute route2, int adminId)
        {
            _logger.Information("Merging routes");

            if (route1 == null)
            {
                _logger.Error("First route is null");
                return null;
            }

            if (route2 == null)
            {
                _logger.Error("Second route is null");
                return null;
            }

            if (route1.RouteId == route2.RouteId)
            {
                _logger.Error("Cannot merge a route with itself");
                return null;
            }

            BusRoute newRoute = new BusRoute();
            newRoute.RouteNumber = route1.RouteNumber + "-" + route2.RouteNumber;
            newRoute.RouteName = route1.RouteName + " / " + route2.RouteName;
            newRoute.Shift = route1.Shift;
            newRoute.Status = "Active";
            newRoute.MergedDate = DateTime.Now;

            List<RouteStop> mergedStops = new List<RouteStop>();

            if (route1.Stops != null)
            {
                for (int i = 0; i < route1.Stops.Count; i++)
                {
                    mergedStops.Add(route1.Stops[i]);
                }
            }

            if (route2.Stops != null)
            {
                for (int i = 0; i < route2.Stops.Count; i++)
                {
                    RouteStop currentStop = route2.Stops[i];
                    bool stopExists = false;

                    for (int j = 0; j < mergedStops.Count; j++)
                    {
                        if (mergedStops[j].StopId == currentStop.StopId)
                        {
                            stopExists = true;
                            break;
                        }
                    }

                    if (stopExists == false)
                    {
                        mergedStops.Add(currentStop);
                    }
                }
            }

            newRoute.Stops = mergedStops;
            newRoute.NumberOfStops = mergedStops.Count;

            _logger.Information("New merged route created with " + newRoute.NumberOfStops + " stops");
            return newRoute;
        }

        public RouteMergeHistory CreateMergeHistory(int originalRoute1Id, int originalRoute2Id, int newRouteId, int adminId)
        {
            RouteMergeHistory history = new RouteMergeHistory();
            history.OriginalRoute1Id = originalRoute1Id;
            history.OriginalRoute2Id = originalRoute2Id;
            history.NewRouteId = newRouteId;
            history.InitiatedByAdminId = adminId;
            history.MergeDate = DateTime.Now;
            history.EffectiveDate = DateTime.Now;
            history.IsNotifiedToStudents = false;

            _logger.Information("Merge history created");
            return history;
        }

        public bool CanMergeRoutes(BusRoute route1, BusRoute route2)
        {
            if (route1 == null || route2 == null)
            {
                _logger.Warning("Cannot merge: One or both routes are null");
                return false;
            }

            if (route1.Shift != route2.Shift)
            {
                _logger.Warning("Cannot merge: Different shifts");
                return false;
            }

            if (route1.Status != "Active")
            {
                _logger.Warning("Cannot merge: Route " + route1.RouteName + " is not active");
                return false;
            }

            if (route2.Status != "Active")
            {
                _logger.Warning("Cannot merge: Route " + route2.RouteName + " is not active");
                return false;
            }

            bool shareStop = RoutesShareStop(route1, route2);

            if (shareStop == false)
            {
                _logger.Warning("Cannot merge: Routes do not share any common stops");
                return false;
            }

            _logger.Information("Routes can be merged");
            return true;
        }

        private bool RoutesShareStop(BusRoute route1, BusRoute route2)
        {
            if (route1.Stops == null || route2.Stops == null)
            {
                return false;
            }

            for (int i = 0; i < route1.Stops.Count; i++)
            {
                int currentStopId = route1.Stops[i].StopId;

                for (int j = 0; j < route2.Stops.Count; j++)
                {
                    if (route2.Stops[j].StopId == currentStopId)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public string GetMergePreview(BusRoute route1, BusRoute route2)
        {
            string preview = "Merge Preview:\n";
            preview = preview + "Route 1: " + route1.RouteName + " (" + GetStopCount(route1) + " stops)\n";
            preview = preview + "Route 2: " + route2.RouteName + " (" + GetStopCount(route2) + " stops)\n";
            preview = preview + "New Route: " + route1.RouteName + " / " + route2.RouteName + "\n";
            preview = preview + "Total Stops: " + (GetStopCount(route1) + GetStopCount(route2)) + "\n";
            preview = preview + "Effective Date: " + DateTime.Now.AddDays(1).ToShortDateString();

            return preview;
        }

        private int GetEstimatedDistance(string location1, string location2)
        {
            if (location1 == location2)
            {
                return 0;
            }

            int hash = (location1.Length + location2.Length) % 10 + 1;
            return hash;
        }

        public List<int> GetAffectedStudents(List<Student> allStudents, int routeId)
        {
            List<int> affectedStudentIds = new List<int>();

            if (allStudents == null)
            {
                return affectedStudentIds;
            }

            for (int i = 0; i < allStudents.Count; i++)
            {
                if (allStudents[i].RouteId == routeId)
                {
                    affectedStudentIds.Add(allStudents[i].StudentId);
                }
            }

            _logger.Information("Found " + affectedStudentIds.Count + " students affected");
            return affectedStudentIds;
        }

        public List<int> GetAffectedDrivers(List<Driver> allDrivers, int routeId)
        {
            List<int> affectedDriverIds = new List<int>();

            if (allDrivers == null)
            {
                return affectedDriverIds;
            }

            for (int i = 0; i < allDrivers.Count; i++)
            {
                if (allDrivers[i].AssignedBus != null && allDrivers[i].AssignedBus.RouteId == routeId)
                {
                    affectedDriverIds.Add(allDrivers[i].DriverId);
                }
            }

            _logger.Information("Found " + affectedDriverIds.Count + " drivers affected");
            return affectedDriverIds;
        }
    }
}