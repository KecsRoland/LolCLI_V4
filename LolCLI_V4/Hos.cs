using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace LolCLI_V4
{
    internal class Hos
    {
        public string Name { get; private set; }
        public string Title { get; private set; }
        public string Category { get; private set; }
        public string Tag { get; private set; }
        public double HP {  get; private set; }
        public double Attackdamage { get; private set; }
        public double Attackdamageperlevel { get; private set; }

        public Hos(string name, string title, string category, string tag, double hP, double attackdamage, double attackdamageperlevel)
        {
            this.Name = name;
            this.Title = title;
            this.Category = category;
            this.Tag = tag;
            this.HP = hP;
            this.Attackdamage = attackdamage;
            this.Attackdamageperlevel = attackdamageperlevel;
        }

        public Hos(string sor)
        {
            string[] adatok = sor.Split(";");
            this.Name = adatok[0];
            this.Title = adatok[1];
            this.Category = adatok[2];
            this.Tag = adatok[3];
            this.HP = double.Parse(adatok[4]);
            this.Attackdamage = double.Parse(adatok[5]);
            this.Attackdamageperlevel = double.Parse(adatok[6]);
        }

        public double ADLevel(int szint, double attackdamage, double attackdamageperlevel)
        {
            if (szint > 18 ||  szint < 1)
            {
                return -1;
            }
            else
            {
                return attackdamage + (szint - 1) * attackdamageperlevel;
            }
        }

        public override string? ToString()
        {
            return $"{Name} - {Title} | Category: {Category}, Tag: {Tag} | HP: {HP}, AD: {Attackdamage}, AD/Level: {Attackdamageperlevel}";
        }
    }
}
