namespace ServicioUsuarios.Models;

public record StatusResponse(
    string Status, 
    string Service, 
    string Version, 
    string Environment, 
    DateTime Timestamp
);
