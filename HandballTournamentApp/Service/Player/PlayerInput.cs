using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandballTournamentApp.Service;

public record PlayerInput(
    string Name,
    string Position,
    string PhotoPath,
    int TeamId
);
    
   
