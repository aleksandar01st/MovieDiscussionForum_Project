import axios from "axios";
// import apiClient from "./apiClient";

// Dohvati health status
export const getHealthStatus = async (hours = 2, service = null) => {
  try {
    const params = new URLSearchParams();
    if (hours) params.append("hours", hours.toString());
    if (service) params.append("service", service);
    // if (max) params.append("max", max.toString());

    const response = await axios.get(
      `http://localhost:8081/api/health-status?${params.toString()}`
    );
    return response.data; // { Items, AvailabilityPercent, UnavailabilityPercent }
  } catch (error) {
    console.error("Greška pri dohvatanju health statusa:", error);
    return { Items: [], AvailabilityPercent: 0, UnavailabilityPercent: 0 };
  }
};
