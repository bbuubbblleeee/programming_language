using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;



public class MovieCredit
{
    public int MovieId { get; set; }

    public string Title { get; set; }

    public List<CastMember> Cast { get; set; } = new List<CastMember>();

    public List<CrewMember> Crew { get; set; } = new List<CrewMember>();
}