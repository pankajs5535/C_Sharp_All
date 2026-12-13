
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp_All.Oops.Inheritance
{
    // WRONG APPROACH: Multiple class inheritance

    class ProductionDepartment
    {
        public void CalculateCost()
        {
            Console.WriteLine("Production Cost Calculation");
        }
    }

    class QualityDepartment
    {
        public void CalculateCost()
        {
            Console.WriteLine("Quality Cost Calculation");
        }
    }

    // C# does not allow this:
    // class ManufacturingProcess : ProductionDepartment, QualityDepartment
    // {
    // }


    // CORRECT APPROACH: Multiple inheritance using interfaces

    interface IProduction
    {
        void CalculateProductionCost();
    }

    interface IQuality
    {
        void CalculateQualityCost();
    }

    interface IBarcode
    {
        void GenerateBarcode();
    }


    public class Multiple_Inheritance : IProduction, IQuality, IBarcode
    {
        public void CalculateProductionCost()
        {
            Console.WriteLine("Production Cost: 50000");
        }

        public void CalculateQualityCost()
        {
            Console.WriteLine("Quality Inspection Cost: 5000");
        }

        public void GenerateBarcode()
        {
            Console.WriteLine("Barcode Generated Successfully");
        }

        public static void Main1(string[] args)
        {
            Console.WriteLine("========== Multiple Inheritance Using Interfaces ==========");
            Multiple_Inheritance obj = new Multiple_Inheritance();

            obj.CalculateProductionCost();
            obj.CalculateQualityCost();
            obj.GenerateBarcode();
        }
    }
}


