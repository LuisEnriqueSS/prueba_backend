namespace ServicioPedidos.Models;

public record StatusResponse(
    string Status, 
    string Service, 
    string Version, 
    string Environment, 
    DateTime Timestamp
);
