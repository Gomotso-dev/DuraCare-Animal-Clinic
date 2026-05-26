using DuraCare_Animal_Clinic;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DuraCare_Animal_Clinic
{
  public class ClinicVisit
    {
        //Field
        private string OnwerName;
        private string PetType;
        private string IsEmergency;

        //Property
        public string onwername { get; set; }
        public string pettype { get; set; }
        public string isemergency { get; set; }

        //Constructor
        public ClinicVisit(string onwername, string pettype, string isemergency)
        {
            OnwerName = onwername;
            PetType = pettype;
            IsEmergency = isemergency;
        }
        
        public virtual double calcBill()
        {
            double total = 0;
            switch (PetType)
            {
                case "Dog":
                    return 350;
                    break;
                case "Cat":
                    return 280;
                    break;
                case "Bird":
                    return 200;
                    break;
                case "Reptile":
                    return 450;
                default:
                    return 0;
            }

            if (IsEmergency == "Yes")
                total += 500;

            return total;
        }

    }


    }


public class LoyaltyVisit : ClinicVisit
{
    private double DiscountRate;

    public double discountrate { get; set; }
    public double Discount { get; }

    public LoyaltyVisit(double discounterate, string onwername, string pettype, string isemergency) : base(onwername, pettype, isemergency)
    {
        DiscountRate = discounterate;
    }

    public LoyaltyVisit(string onwername, string pettype, string isemergency, double discount) : base(onwername, pettype, isemergency)
    {
        Discount = discount;
    }

    public override double calcBill()
    {
        double discount;
        double total = base.calcBill();

        discount = total * 0.1;

        return total - discount;
    }
}

