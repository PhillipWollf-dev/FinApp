using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

//split general, home, car, and retirement calcs into classes
//check prof message for how to go about csv

namespace ProgProjectPart2_PhillipWollf 
{
    public partial class FinApp : Form
    {
        public class SingleTaxBracket
        {
            public decimal MinIncome { get; set; }
            public decimal MaxIncome { get; set; }
            public decimal TaxRate { get; set; }
            public decimal BaseTax { get; set; }
            public decimal PropTax { get; set; }  // Changed to decimal
            public decimal CarSalesTax { get; set; }  // Changed to decimal
            public decimal StandardDeduction { get; set; }
        }

        public class MarriedTaxBracket
        {
            public decimal MinIncome { get; set; }
            public decimal MaxIncome { get; set; }
            public decimal TaxRate { get; set; }
            public decimal BaseTax { get; set; }
            public decimal PropTax { get; set; }  // Changed to decimal
            public decimal CarSalesTax { get; set; }  // Changed to decimal
            public decimal StandardDeduction { get; set; }
        }

        public class StateTaxInfo
        {
            public List<SingleTaxBracket> SingleBrackets { get; set; } = new List<SingleTaxBracket>();
            public List<MarriedTaxBracket> MarriedBrackets { get; set; } = new List<MarriedTaxBracket>();
        }

        private readonly Dictionary<string, StateTaxInfo> stateTaxInfos;

        public class FedTaxBracket
        {
            public decimal MinIncome { get; set; }
            public decimal MaxIncome { get; set; }
            public decimal TaxRate { get; set; }
            public decimal BaseTax { get; set; }
            public decimal StandardDeduction { get; set; }
        }

        public class FedTaxInfo
        {
            public List<FedTaxBracket> Brackets { get; set; } = new List<FedTaxBracket>();
        }

        private readonly Dictionary<string, FedTaxInfo> FedTaxInfos;

        // Instance variables - all converted to decimal
        private decimal GrossInc;
        private decimal StateTax;
        private decimal FedTax;
        private decimal Mortgage;
        private decimal HomeInsurance;  // Changed to decimal
        private decimal Utilities;
        private decimal CarPayment;     // Changed to decimal
        private decimal CarInsurance;   // Changed to decimal
        private decimal Investments;
        private decimal LeftoverMoney;
        private decimal AnnualGrossIncome;
        private decimal AnnualNetIncome;
        private decimal HomeValue;      // Changed to decimal
        private decimal CarValue;       // Changed to decimal
        private decimal Needs;
        private decimal Wants;
        private decimal Savings;
        private decimal homeLoanLength; // Changed to decimal
        private decimal homeLoanDP;
        private decimal homeLoanRate;
        private decimal carLoanLength;  // Changed to decimal
        private decimal carLoanDP;
        private decimal carLoanRate;
        private int yearsTilRetirement;
        private decimal ytrInMonths;
        private int currAge;
        private int retireEndAge;
        private decimal currRetireAcc;  // Changed to decimal
        private decimal endingRetireAcc; // Changed to decimal
        private decimal tenPInMonths = 0.0083m;  // Changed to decimal
        private decimal PropertyTaxMonthly;      // Changed to decimal
        private decimal SalesTaxMontly;          // Changed to decimal
        private decimal carInsuranceMultiplier;  // Changed to decimal
        private decimal homeInsuranceMultiplier; // Changed to decimal

        public FinApp()
        {
            InitializeComponent();
            this.Load += FinApp_Load;

            FedTaxInfos = new Dictionary<string, FedTaxInfo>
            {
                {
                    "Single", new FedTaxInfo
                    {
                        Brackets = new List<FedTaxBracket>
                        {
                            new FedTaxBracket { MinIncome = 0m, MaxIncome = 11600m, TaxRate = 0.10m, BaseTax = 0m, StandardDeduction = 14000m },
                            new FedTaxBracket { MinIncome = 11600.01m, MaxIncome = 47150m, TaxRate = 0.12m, BaseTax = 1160m, StandardDeduction = 14000m },
                            new FedTaxBracket { MinIncome = 47150.01m, MaxIncome = 100525m, TaxRate = 0.22m, BaseTax = 5425.88m, StandardDeduction = 14000m },
                            new FedTaxBracket { MinIncome = 100525.01m, MaxIncome = 191950m, TaxRate = 0.24m, BaseTax = 17168.16m, StandardDeduction = 14000m },
                            new FedTaxBracket { MinIncome = 191950.01m, MaxIncome = 243725m, TaxRate = 0.32m, BaseTax = 39109.92m, StandardDeduction = 14000m },
                            new FedTaxBracket { MinIncome = 243725.01m, MaxIncome = 609350m, TaxRate = 0.35m, BaseTax = 55677.60m, StandardDeduction = 14000m },
                            new FedTaxBracket { MinIncome = 609350.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.37m, BaseTax = 183646m, StandardDeduction = 14000m }
                        }
                    }
                },
                {
                    "Married Filing Jointly", new FedTaxInfo
                    {
                        Brackets = new List<FedTaxBracket>
                        {
                            new FedTaxBracket { MinIncome = 0m, MaxIncome = 23850m, TaxRate = 0.10m, BaseTax = 0m, StandardDeduction = 28000m },
                            new FedTaxBracket { MinIncome = 23850.01m, MaxIncome = 96950m, TaxRate = 0.12m, BaseTax = 2385m, StandardDeduction = 28000m },
                            new FedTaxBracket { MinIncome = 96950.01m, MaxIncome = 206700m, TaxRate = 0.22m, BaseTax = 11156.88m, StandardDeduction = 28000m },
                            new FedTaxBracket { MinIncome = 206700.01m, MaxIncome = 394600m, TaxRate = 0.24m, BaseTax = 35301.66m, StandardDeduction = 28000m },
                            new FedTaxBracket { MinIncome = 394600.01m, MaxIncome = 501050m, TaxRate = 0.32m, BaseTax = 80397.42m, StandardDeduction = 28000m },
                            new FedTaxBracket { MinIncome = 501050.01m, MaxIncome = 751600m, TaxRate = 0.35m, BaseTax = 114461.10m, StandardDeduction = 28000m },
                            new FedTaxBracket { MinIncome = 751600.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.37m, BaseTax = 202153.25m, StandardDeduction = 28000m }
                        }
                    }
                }
            };

            stateTaxInfos = new Dictionary<string, StateTaxInfo>
            {
                {
                    "Arizona", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 27800m, TaxRate = 0.025m, BaseTax = 0m, PropTax = 0.0072m, CarSalesTax = 0.056m, StandardDeduction = 14600m },
                            new SingleTaxBracket { MinIncome = 27800.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0259m, BaseTax = 695m, PropTax = 0.0072m, CarSalesTax = 0.056m, StandardDeduction = 14600m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 27272m, TaxRate = 0.0255m, BaseTax = 0m, PropTax = 0.0072m, CarSalesTax = 0.056m, StandardDeduction = 29200m },
                            new MarriedTaxBracket { MinIncome = 27271.01m, MaxIncome = 54544m, TaxRate = 0.0298m, BaseTax = 695.44m, PropTax = 0.0072m, CarSalesTax = 0.056m, StandardDeduction = 29200m },
                            new MarriedTaxBracket { MinIncome = 54544.01m, MaxIncome = 81816m, TaxRate = 0.0349m, BaseTax = 1508.18m, PropTax = 0.0072m, CarSalesTax = 0.056m, StandardDeduction = 29200m },
                            new MarriedTaxBracket { MinIncome = 81816.01m, MaxIncome = 109088m, TaxRate = 0.0424m, BaseTax = 2459.97m, PropTax = 0.0072m, CarSalesTax = 0.056m, StandardDeduction = 29200m },
                            new MarriedTaxBracket { MinIncome = 109088.01m, MaxIncome = 136360m, TaxRate = 0.045m, BaseTax = 3616.30m, PropTax = 0.0072m, CarSalesTax = 0.056m, StandardDeduction = 29200m },
                            new MarriedTaxBracket { MinIncome = 136360.01m, MaxIncome = 163632m, TaxRate = 0.0475m, BaseTax = 4843.54m, PropTax = 0.0072m, CarSalesTax = 0.056m, StandardDeduction = 29200m },
                            new MarriedTaxBracket { MinIncome = 163632.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.05m, BaseTax = 6138.96m, PropTax = 0.0072m, CarSalesTax = 0.056m, StandardDeduction = 29200m }
                        }
                    }
                },
                {
                    "Alabama", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 500m, TaxRate = 0.02m, BaseTax = 0m, PropTax = 0.0033m, CarSalesTax = 0.02m, StandardDeduction = 3000m },
                            new SingleTaxBracket { MinIncome = 500.01m, MaxIncome = 3000m, TaxRate = 0.04m, BaseTax = 10m, PropTax = 0.0033m, CarSalesTax = 0.02m, StandardDeduction = 3000m },
                            new SingleTaxBracket { MinIncome = 3000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.05m, BaseTax = 134.99m, PropTax = 0.0033m, CarSalesTax = 0.02m, StandardDeduction = 3000m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 1000m, TaxRate = 0.02m, BaseTax = 0m, PropTax = 0.0033m, CarSalesTax = 0.0033m, StandardDeduction = 8500m },
                            new MarriedTaxBracket { MinIncome = 1000.01m, MaxIncome = 6000m, TaxRate = 0.04m, BaseTax = 20m, PropTax = 0.0033m, CarSalesTax = 0.0033m, StandardDeduction = 8500m },
                            new MarriedTaxBracket { MinIncome = 6000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.05m, BaseTax = 220m, PropTax = 0.0033m, CarSalesTax = 0.0033m, StandardDeduction = 8500m }
                        }
                    }
                },
                {
                    "Alaska", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0104m, CarSalesTax = 0m, StandardDeduction = 0m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0104m, CarSalesTax = 0m, StandardDeduction = 0m }
                        }
                    }
                },
                {
                    "Arkansas", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 5499m, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0052m, CarSalesTax = 0.065m, StandardDeduction = 2340m },
                            new SingleTaxBracket { MinIncome = 5499.01m, MaxIncome = 10899m, TaxRate = 0.02m, BaseTax = 0m, PropTax = 0.0052m, CarSalesTax = 0.065m, StandardDeduction = 2340m },
                            new SingleTaxBracket { MinIncome = 10899.01m, MaxIncome = 15599m, TaxRate = 0.03m, BaseTax = 107.99m, PropTax = 0.0052m, CarSalesTax = 0.065m, StandardDeduction = 2340m },
                            new SingleTaxBracket { MinIncome = 15599.01m, MaxIncome = 25699m, TaxRate = 0.034m, BaseTax = 248.98m, PropTax = 0.0052m, CarSalesTax = 0.065m, StandardDeduction = 2340m },
                            new SingleTaxBracket { MinIncome = 25699.01m, MaxIncome = 92300m, TaxRate = 0.039m, BaseTax = 2846.41m, PropTax = 0.0052m, CarSalesTax = 0.065m, StandardDeduction = 2340m },
                            new SingleTaxBracket { MinIncome = 92300.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.039m, BaseTax = 0m, PropTax = 0.0052m, CarSalesTax = 0.065m, StandardDeduction = 2340m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0.02m, MaxIncome = 4500m, TaxRate = 0.02m, BaseTax = 0.02m, PropTax = 0.0052m, CarSalesTax = 0.065m, StandardDeduction = 4680m },
                            new MarriedTaxBracket { MinIncome = 4500.01m, MaxIncome = decimal.MaxValue, BaseTax = 90m, PropTax = 0.0052m, CarSalesTax = 0.065m, StandardDeduction = 4680m }
                        }
                    }
                },
                {
                    "California", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 10756m, TaxRate = 0.01m, BaseTax = 0m, PropTax = 0.0074m, CarSalesTax = 0.0725m, StandardDeduction = 5540m },
                            new SingleTaxBracket { MinIncome = 10756.01m, MaxIncome = 25499m, TaxRate = 0.02m, BaseTax = 107.56m, PropTax = 0.0074m, CarSalesTax = 0.0725m, StandardDeduction = 5540m },
                            new SingleTaxBracket { MinIncome = 25499.01m, MaxIncome = 40245m, TaxRate = 0.04m, BaseTax = 402.42m, PropTax = 0.0074m, CarSalesTax = 0.0725m, StandardDeduction = 5540m },
                            new SingleTaxBracket { MinIncome = 40245.01m, MaxIncome = 55866m, TaxRate = 0.06m, BaseTax = 992.26m, PropTax = 0.0074m, CarSalesTax = 0.0725m, StandardDeduction = 5540m },
                            new SingleTaxBracket { MinIncome = 55866.01m, MaxIncome = 70606m, TaxRate = 0.08m, BaseTax = 1929.52m, PropTax = 0.0074m, CarSalesTax = 0.0725m, StandardDeduction = 5540m },
                            new SingleTaxBracket { MinIncome = 70606.01m, MaxIncome = 360659m, TaxRate = 0.093m, BaseTax = 3108.72m, PropTax = 0.0074m, CarSalesTax = 0.0725m, StandardDeduction = 5540m },
                            new SingleTaxBracket { MinIncome = 360659.01m, MaxIncome = 432787m, TaxRate = 0.103m, BaseTax = 30083.65m, PropTax = 0.0074m, CarSalesTax = 0.0725m, StandardDeduction = 5540m },
                            new SingleTaxBracket { MinIncome = 432787.01m, MaxIncome = 721314m, TaxRate = 0.113m, BaseTax = 37512.83m , PropTax = 0.0074m, CarSalesTax = 0.0725m, StandardDeduction = 5540m },
                            new SingleTaxBracket { MinIncome = 721314.01m, MaxIncome = 1000000m, TaxRate = 0.123m, BaseTax = 70116.27m , PropTax = 0.0074m, CarSalesTax = 0.0725m, StandardDeduction = 5540m },
                            new SingleTaxBracket { MinIncome = 1000000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.133m, BaseTax = 104394.65m, PropTax = 0.0074m, CarSalesTax = 0.0725m, StandardDeduction = 5540m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 21512m, TaxRate = 0.01m, BaseTax = 0m, PropTax = 0.0074m, CarSalesTax = 0.0725m, StandardDeduction = 11080m },
                            new MarriedTaxBracket { MinIncome = 21512.01m, MaxIncome = 50998m, TaxRate = 0.02m, BaseTax = 215.12m, PropTax = 0.0074m, CarSalesTax = 0.0725m, StandardDeduction = 11080m },
                            new MarriedTaxBracket { MinIncome = 50998.01m, MaxIncome = 80490m, TaxRate = 0.04m, BaseTax = 804.84m, PropTax = 0.0074m, CarSalesTax = 0.0725m, StandardDeduction = 11080m },
                            new MarriedTaxBracket { MinIncome = 80490.01m, MaxIncome = 111732m, TaxRate = 0.06m, BaseTax = 1984.52m, PropTax = 0.0074m, CarSalesTax = 0.0725m, StandardDeduction = 11080m },
                            new MarriedTaxBracket { MinIncome = 111732.01m, MaxIncome = 141212m, TaxRate = 0.08m, BaseTax = 3859.04m, PropTax = 0.0074m, CarSalesTax = 0.0725m, StandardDeduction = 11080m },
                            new MarriedTaxBracket { MinIncome = 141212.01m, MaxIncome = 721318m, TaxRate = 0.093m, BaseTax = 6217.44m, PropTax = 0.0074m, CarSalesTax = 0.0725m, StandardDeduction = 11080m },
                            new MarriedTaxBracket { MinIncome = 721318.01m, MaxIncome = 865574m, TaxRate = 0.103m, BaseTax = 60167.30m, PropTax = 0.0074m, CarSalesTax = 0.0725m, StandardDeduction = 11080m },
                            new MarriedTaxBracket { MinIncome = 865574.01m, MaxIncome = 1442628m, TaxRate = 0.113m, BaseTax = 75025.67m, PropTax = 0.0074m, CarSalesTax = 0.0725m, StandardDeduction = 11080m },
                            new MarriedTaxBracket { MinIncome = 1442628.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.123m, BaseTax = 140232.77m, PropTax = 0.0074m, CarSalesTax = 0.0725m, StandardDeduction = 11080m }
                        }
                    }
                },
                {
                    "Colorado", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.0425m, BaseTax  = 0m, PropTax = 0.006m, CarSalesTax = 0.029m, StandardDeduction = 0m },
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.0425m, BaseTax  = 0m, PropTax = 0.006m, CarSalesTax = 0.029m, StandardDeduction = 0m }
                        }
                    }
                },
                {
                    "Connecticut", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 10000m, TaxRate = 0.02m, BaseTax = 0m, PropTax = 0.0163m, CarSalesTax = 0.0635m, StandardDeduction = 15000m },
                            new SingleTaxBracket { MinIncome = 10000.01m, MaxIncome = 50000m, TaxRate = 0.045m, BaseTax = 200m, PropTax = 0.0163m, CarSalesTax = 0.0635m, StandardDeduction = 15000m },
                            new SingleTaxBracket { MinIncome = 50000.01m, MaxIncome = 100000m, TaxRate = 0.055m, BaseTax = 2399.99m, PropTax = 0.0163m, CarSalesTax = 0.0635m, StandardDeduction = 15000m },
                            new SingleTaxBracket { MinIncome = 100000.01m, MaxIncome = 200000m, TaxRate = 0.06m, BaseTax = 5149.99m, PropTax = 0.0163m, CarSalesTax = 0.0635m, StandardDeduction = 15000m },
                            new SingleTaxBracket { MinIncome = 200000.01m, MaxIncome = 250000m, TaxRate = 0.065m, BaseTax = 11149.99m, PropTax = 0.0163m, CarSalesTax = 0.0635m, StandardDeduction = 15000m },
                            new SingleTaxBracket { MinIncome = 250000.01m, MaxIncome = 500000m, TaxRate = 0.069m, BaseTax = 14399.99m, PropTax = 0.0163m, CarSalesTax = 0.0635m, StandardDeduction = 15000m },
                            new SingleTaxBracket { MinIncome = 500000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0699m, BaseTax = 31649.99m, PropTax = 0.0163m, CarSalesTax = 0.0635m, StandardDeduction = 15000m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 20000m, TaxRate = 0.02m, BaseTax = 0m, PropTax = 0.0163m, CarSalesTax = 0.0635m, StandardDeduction = 30000m },
                            new MarriedTaxBracket { MinIncome = 20000.01m,  MaxIncome = 100000m, TaxRate = 0.045m, PropTax = 0.0163m, CarSalesTax = 0.0635m, StandardDeduction = 30000m },
                            new MarriedTaxBracket { MinIncome = 100000.01m, MaxIncome = 200000m, TaxRate = 0.055m, BaseTax = 4600m, PropTax = 0.0163m, CarSalesTax = 0.0635m, StandardDeduction = 30000m },
                            new MarriedTaxBracket { MinIncome = 200000.01m, MaxIncome = 400000m, TaxRate = 0.06m, BaseTax = 10100m, PropTax = 0.0163m, CarSalesTax = 0.0635m, StandardDeduction = 30000m },
                            new MarriedTaxBracket { MinIncome = 400000.01m, MaxIncome = 500000m, TaxRate = 0.065m, BaseTax = 22100m, PropTax = 0.0163m, CarSalesTax = 0.0635m, StandardDeduction = 30000m },
                            new MarriedTaxBracket { MinIncome = 500000.01m, MaxIncome = 1000000m, TaxRate = 0.069m, BaseTax = 28600m, PropTax = 0.0163m, CarSalesTax = 0.0635m, StandardDeduction = 30000m },
                            new MarriedTaxBracket { MinIncome = 1000000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0699m, BaseTax = 63100m, PropTax = 0.0163m, CarSalesTax = 0.0635m, StandardDeduction = 30000m }
                        }
                    }
                },
                {
                    "Delaware", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 2000m, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0043m, CarSalesTax = 0m, StandardDeduction = 3250m },
                            new SingleTaxBracket { MinIncome = 2000.01m, MaxIncome = 5000m, TaxRate = 0.022m, BaseTax = 0m, PropTax = 0.0043m, CarSalesTax = 0m, StandardDeduction = 3250m },
                            new SingleTaxBracket { MinIncome = 5000.01m, MaxIncome = 10000m, TaxRate = 0.039m, BaseTax = 65.99m, PropTax = 0.0043m, CarSalesTax = 0m, StandardDeduction = 3250m },
                            new SingleTaxBracket { MinIncome = 10000.01m, MaxIncome = 20000m, TaxRate = 0.048m, BaseTax = 260.99m, PropTax = 0.0043m, CarSalesTax = 0m, StandardDeduction = 3250m },
                            new SingleTaxBracket { MinIncome = 20000.01m, MaxIncome = 25000m, TaxRate = 0.052m, BaseTax = 740.99m, PropTax = 0.0043m, CarSalesTax = 0m, StandardDeduction = 3250m },
                            new SingleTaxBracket { MinIncome = 25000.01m, MaxIncome = 60000m, TaxRate = 0.055m, BaseTax = 1000.99m, PropTax = 0.0043m, CarSalesTax = 0m, StandardDeduction = 3250m },
                            new SingleTaxBracket { MinIncome = 60000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.066m, BaseTax = 2925.99m, PropTax = 0.0043m, CarSalesTax = 0m, StandardDeduction = 3250m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 2000m, TaxRate = 0.00m, BaseTax = 0m, PropTax = 0.0043m, CarSalesTax = 0m, StandardDeduction = 6500m },
                            new MarriedTaxBracket { MinIncome = 2000.01m, MaxIncome = 5000m, TaxRate = 0.022m, BaseTax = 0m, PropTax = 0.0043m, CarSalesTax = 0m, StandardDeduction = 6500m },
                            new MarriedTaxBracket { MinIncome = 5000.01m, MaxIncome = 10000m, TaxRate = 0.039m, BaseTax = 66m, PropTax = 0.0043m, CarSalesTax = 0m, StandardDeduction = 6500m },
                            new MarriedTaxBracket { MinIncome = 10000.01m, MaxIncome = 20000m, TaxRate = 0.048m, BaseTax = 261m, PropTax = 0.0043m, CarSalesTax = 0m, StandardDeduction = 6500m },
                            new MarriedTaxBracket { MinIncome = 20000.01m, MaxIncome = 25000m, TaxRate = 0.052m, BaseTax = 741m, PropTax = 0.0043m, CarSalesTax = 0m, StandardDeduction = 6500m },
                            new MarriedTaxBracket { MinIncome = 25000.01m, MaxIncome = 60000m, TaxRate = 0.0555m, BaseTax = 1001m, PropTax = 0.0043m, CarSalesTax = 0m, StandardDeduction = 6500m },
                            new MarriedTaxBracket { MinIncome = 60000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.066m, BaseTax = 2943.50m, PropTax = 0.0043m, CarSalesTax = 0m, StandardDeduction = 6500m }
                        }
                    }
                },
                {
                    "Florida", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0097m, CarSalesTax = 0.06m, StandardDeduction = 14600m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0097m, CarSalesTax = 0.06m, StandardDeduction = 29200m }
                        }
                    }
                },
                {
                    "Georgia", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.0539m, BaseTax = 0m, PropTax = 0.0083m, CarSalesTax = 0.07m, StandardDeduction = 12000m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.0539m, BaseTax = 0m, PropTax = 0.0083m, CarSalesTax = 0.07m, StandardDeduction = 24000m }
                        }
                    }
                },
                {
                    "Hawaii", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 2400m, TaxRate = 0.014m, BaseTax = 0m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 4400m },
                            new SingleTaxBracket { MinIncome = 2400.01m, MaxIncome = 4800m, TaxRate = 0.032m, BaseTax = 33.60m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 4400m },
                            new SingleTaxBracket { MinIncome = 4800.01m, MaxIncome = 9600m, TaxRate = 0.055m, BaseTax = 110.40m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 4400m },
                            new SingleTaxBracket { MinIncome = 9600.01m, MaxIncome = 14400m, TaxRate = 0.064m, BaseTax = 374.40m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 4400m },
                            new SingleTaxBracket { MinIncome = 14400.01m, MaxIncome = 19200m, TaxRate = 0.068m, BaseTax = 681.60m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 4400m },
                            new SingleTaxBracket { MinIncome = 19200.01m, MaxIncome = 24000m, TaxRate = 0.072m, BaseTax = 1007.99m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 4400m },
                            new SingleTaxBracket { MinIncome = 24000.01m, MaxIncome = 36000m, TaxRate = 0.076m, BaseTax = 1353.59m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 4400m },
                            new SingleTaxBracket { MinIncome = 36000.01m, MaxIncome = 48000m, TaxRate = 0.079m, BaseTax = 2265.59m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 4400m },
                            new SingleTaxBracket { MinIncome = 48000.01m, MaxIncome = 150000m, TaxRate = 0.0825m, BaseTax = 3213.59m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 4400m },
                            new SingleTaxBracket { MinIncome = 150000.01m, MaxIncome = 175000m, TaxRate = 0.09m, BaseTax = 11597.99m , PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 4400m },
                            new SingleTaxBracket { MinIncome = 175000.01m, MaxIncome = 200000m, TaxRate = 0.1m, BaseTax = 13847.99m , PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 4400m },
                            new SingleTaxBracket { MinIncome = 200000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.11m, BaseTax = 16347.99m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 4400m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 4800m, TaxRate = 0.014m, BaseTax = 0m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 8800m },
                            new MarriedTaxBracket { MinIncome = 4800.01m, MaxIncome = 9600m, TaxRate = 0.032m, BaseTax = 67.20m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 8800m },
                            new MarriedTaxBracket { MinIncome = 9600.01m, MaxIncome = 19200m, TaxRate = 0.055m, BaseTax = 220.80m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 8800m },
                            new MarriedTaxBracket { MinIncome = 19200.01m, MaxIncome = 28800m, TaxRate = 0.064m, BaseTax = 748.80m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 8800m },
                            new MarriedTaxBracket { MinIncome = 28800.01m, MaxIncome = 38400m, TaxRate = 0.068m, BaseTax = 1363.20m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 8800m },
                            new MarriedTaxBracket { MinIncome = 38400.01m, MaxIncome = 48000m, TaxRate = 0.072m, BaseTax = 2016m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 8800m },
                            new MarriedTaxBracket { MinIncome = 48000.01m, MaxIncome = 72000m, TaxRate = 0.076m, BaseTax = 2707.20m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 8800m },
                            new MarriedTaxBracket { MinIncome = 72000.01m, MaxIncome = 96000m, TaxRate = 0.079m, BaseTax = 4531.20m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 8800m },
                            new MarriedTaxBracket { MinIncome = 96000.01m, MaxIncome = 300000m, TaxRate = 0.0825m, BaseTax = 6427.20m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 8800m },
                            new MarriedTaxBracket { MinIncome = 300000.01m, MaxIncome = 350000m, TaxRate = 0.09m, BaseTax = 23257.20m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 8800m },
                            new MarriedTaxBracket { MinIncome = 350000.01m, MaxIncome = 400000m, TaxRate = 0.1m, BaseTax = 27757.20m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 8800m },
                            new MarriedTaxBracket { MinIncome = 400000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.11m, BaseTax = 32757.20m, PropTax = 0.0026m, CarSalesTax = 0.04m, StandardDeduction = 8800m }
                        }
                    }
                },
                {
                    "Idaho", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 4673m, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0069m, CarSalesTax = 0.06m, StandardDeduction = 4489m },
                            new SingleTaxBracket { MinIncome = 4673.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.05695m, BaseTax = 0m, PropTax = 0.0069m, CarSalesTax = 0.06m, StandardDeduction = 4489m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 9346m, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0069m, CarSalesTax = 0.06m, StandardDeduction = 8978m },
                            new MarriedTaxBracket { MinIncome = 9346.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.05695m, BaseTax = 0m, PropTax = 0.0069m, CarSalesTax = 0.06m, StandardDeduction = 8978m },
                        }
                    }
                },
                {
                    "Illinois", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.0495m, BaseTax = 0m, PropTax = 0.0173m, CarSalesTax =  0.0625m, StandardDeduction = 2775m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.0495m, BaseTax = 0m, PropTax = 0.0173m, CarSalesTax =  0.0625m, StandardDeduction = 2775m }
                        }
                    }
                },
                {
                    "Indiana", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.0305m, BaseTax = 0m, PropTax = 0.0085m, CarSalesTax = 0.07m, StandardDeduction = 1000m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.0305m, BaseTax = 0m, PropTax = 0.0085m, CarSalesTax = 0.07m, StandardDeduction = 2000m }
                        }
                    }
                },
                {
                    "Iowa", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 6210m, TaxRate = 0.044m, BaseTax = 0m, PropTax = 0.0129m, CarSalesTax = 0.05m, StandardDeduction = 0m },
                            new SingleTaxBracket { MinIncome = 6210.01m, MaxIncome = 31050m, TaxRate = 0.0482m, BaseTax = 273.24m, PropTax = 0.0129m, CarSalesTax = 0.05m, StandardDeduction = 0m },
                            new SingleTaxBracket { MinIncome = 31050.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.057m, BaseTax = 1470.53m, PropTax = 0.0129m, CarSalesTax = 0.05m, StandardDeduction = 0m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 12420m, TaxRate = 0.044m, BaseTax = 0m, PropTax = 0.0129m, CarSalesTax = 0.05m, StandardDeduction = 0m },
                            new MarriedTaxBracket { MinIncome = 12420.01m, MaxIncome = 62100m, TaxRate = 0.0482m, BaseTax = 546.48m, PropTax = 0.0129m, CarSalesTax = 0.05m, StandardDeduction = 0m },
                            new MarriedTaxBracket { MinIncome = 62100.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.057m, BaseTax = 2941.06m, PropTax = 0.0129m, CarSalesTax = 0.05m, StandardDeduction = 0m }
                        }
                    }
                },
                {
                    "Kansas", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 23000m, TaxRate = 0.052m, BaseTax = 0m, PropTax = 0.0129m, CarSalesTax = 0.075m, StandardDeduction = 3605m },
                            new SingleTaxBracket { MinIncome = 23000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0558m, BaseTax = 1196m, PropTax = 0.0129m, CarSalesTax = 0.075m, StandardDeduction = 3605m },
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 46000m, TaxRate = 0.052m, BaseTax = 0m, PropTax = 0.0129m, CarSalesTax = 0.075m, StandardDeduction = 8240m },
                            new MarriedTaxBracket { MinIncome = 46000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0558m, BaseTax = 2392m, PropTax = 0.0129m, CarSalesTax = 0.075m, StandardDeduction = 8240m }
                        }
                    }
                },
                {
                    "Kentucky", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.04m, BaseTax = 0m, PropTax = 0.0072m, CarSalesTax = 0.06m, StandardDeduction = 3160m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.04m, BaseTax = 0m, PropTax = 0.0072m, CarSalesTax = 0.06m, StandardDeduction = 6320m }
                        }
                    }
                },
                {
                    "Louisiana", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.03m, BaseTax = 0m, PropTax = 0.0018m, CarSalesTax = 0.05m, StandardDeduction = 4500m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.03m, BaseTax = 0m, PropTax = 0.0018m, CarSalesTax = 0.05m, StandardDeduction = 9000m }
                        }
                    }
                },
                {
                    "Maine", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 26050m, TaxRate = 0.058m, BaseTax = 0m, PropTax = 0.0109m, CarSalesTax = 0.055m, StandardDeduction = 0m },
                            new SingleTaxBracket { MinIncome = 26050.01m, MaxIncome = 61600m, TaxRate = 0.0675m, BaseTax = 1510.9m, PropTax = 0.0109m, CarSalesTax = 0.055m, StandardDeduction = 0m },
                            new SingleTaxBracket { MinIncome = 61600.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0715m, BaseTax = 3910.52m, PropTax = 0.0109m, CarSalesTax = 0.055m, StandardDeduction = 0m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 52100m, TaxRate = 0.058m, BaseTax = 0m, PropTax = 0.0109m, CarSalesTax = 0.055m, StandardDeduction = 0m },
                            new MarriedTaxBracket { MinIncome = 52100.01m, MaxIncome = 123250m, TaxRate = 0.0675m, BaseTax = 3021.8m, PropTax = 0.0109m, CarSalesTax = 0.055m, StandardDeduction = 0m },
                            new MarriedTaxBracket { MinIncome = 123250.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0715m, BaseTax = 7824.42m, PropTax = 0.0109m, CarSalesTax = 0.055m, StandardDeduction = 0m }
                        }
                    }
                },
                {
                    "Maryland", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 1000m, TaxRate = 0.02m, BaseTax = 0m, PropTax = 0.0087m, CarSalesTax = 0.06m, StandardDeduction = 0m },
                            new SingleTaxBracket { MinIncome = 1000.01m, MaxIncome = 2000m, TaxRate = 0.03m, BaseTax = 20m, PropTax = 0.0087m, CarSalesTax = 0.06m, StandardDeduction = 0m },
                            new SingleTaxBracket { MinIncome = 2000.01m, MaxIncome = 3000m, TaxRate = 0.04m, BaseTax = 49.99m, PropTax = 0.0087m, CarSalesTax = 0.06m, StandardDeduction = 0m },
                            new SingleTaxBracket { MinIncome = 3000.01m, MaxIncome = 100000m, TaxRate = 0.0475m, BaseTax = 89.99m, PropTax = 0.0087m, CarSalesTax = 0.06m, StandardDeduction = 0m },
                            new SingleTaxBracket { MinIncome = 100000.01m, MaxIncome = 125000m, TaxRate = 0.05m, BaseTax = 4697.49m, PropTax = 0.0087m, CarSalesTax = 0.06m, StandardDeduction = 0m },
                            new SingleTaxBracket { MinIncome = 125000.01m, MaxIncome = 150000m, TaxRate = 0.0525m, BaseTax = 6009.99m, PropTax = 0.0087m, CarSalesTax = 0.06m, StandardDeduction = 0m },
                            new SingleTaxBracket { MinIncome = 150000.01m, MaxIncome = 250000m, TaxRate = 0.055m, BaseTax = 7322.49m, PropTax = 0.0087m, CarSalesTax = 0.06m, StandardDeduction = 0m },
                            new SingleTaxBracket { MinIncome = 250000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0575m, BaseTax = 12822.49m, PropTax = 0.0087m, CarSalesTax = 0.06m, StandardDeduction = 0m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 1000m, TaxRate = 0.02m, BaseTax = 0m, PropTax = 0.0087m, CarSalesTax = 0.06m, StandardDeduction = 0m },
                            new MarriedTaxBracket { MinIncome = 1000.01m, MaxIncome = 2000m, TaxRate = 0.03m, BaseTax = 20m, PropTax = 0.0087m, CarSalesTax = 0.06m, StandardDeduction = 0m },
                            new MarriedTaxBracket { MinIncome = 2000.01m, MaxIncome = 3000m, TaxRate = 0.04m, BaseTax = 49.99m, PropTax = 0.0087m, CarSalesTax = 0.06m, StandardDeduction = 0m },
                            new MarriedTaxBracket { MinIncome = 3000.01m, MaxIncome = 150000m, TaxRate = 0.0475m, BaseTax = 89.99m, PropTax = 0.0087m, CarSalesTax = 0.06m, StandardDeduction = 0m },
                            new MarriedTaxBracket { MinIncome = 150000.01m, MaxIncome = 175000m, TaxRate = 0.05m, BaseTax = 7072.49m, PropTax = 0.0087m, CarSalesTax = 0.06m, StandardDeduction = 0m },
                            new MarriedTaxBracket { MinIncome = 175000.01m, MaxIncome = 225000m, TaxRate = 0.0525m, BaseTax = 8322.49m, PropTax = 0.0087m, CarSalesTax = 0.06m, StandardDeduction = 0m },
                            new MarriedTaxBracket { MinIncome = 225000.01m, MaxIncome = 300000m, TaxRate = 0.055m, BaseTax = 10947.49m, PropTax = 0.0087m, CarSalesTax = 0.06m, StandardDeduction = 0m },
                            new MarriedTaxBracket { MinIncome = 300000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0575m, BaseTax = 15072.49m, PropTax = 0.0087m, CarSalesTax = 0.06m, StandardDeduction = 0m }
                        }
                    }
                },
                {
                    "Massachusetts", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 8000, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0104m, CarSalesTax = 0.0625m, StandardDeduction = 4400m },
                            new SingleTaxBracket { MinIncome = 8000.01m, MaxIncome = 1000000m, TaxRate = 0.05m, BaseTax = 0m, PropTax = 0.0104m, CarSalesTax = 0.0625m, StandardDeduction = 4400m },
                            new SingleTaxBracket { MinIncome = 1000000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.09m, BaseTax = 49600m, PropTax = 0.0104m, CarSalesTax = 0.0625m, StandardDeduction = 4400m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 8000, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0104m, CarSalesTax = 0.0625m, StandardDeduction = 8800m },
                            new MarriedTaxBracket { MinIncome = 8000.01m, MaxIncome = 1000000m, TaxRate = 0.05m, BaseTax = 0m, PropTax = 0.0104m, CarSalesTax = 0.0625m, StandardDeduction = 8800m },
                            new MarriedTaxBracket { MinIncome = 1000000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.09m, BaseTax = 49600m, PropTax = 0.0104m, CarSalesTax = 0.0625m, StandardDeduction = 8800m }
                        }
                    }
                },
                {
                    "Michigan", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket {MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.0425m, BaseTax = 0m, PropTax = 0.0162m, CarSalesTax = 0.06m, StandardDeduction = 0m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket {MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.0425m, BaseTax = 0m, PropTax = 0.0162m, CarSalesTax = 0.06m, StandardDeduction = 0m }

                        }
                    }
                },
                {
                    "Minnesota", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 32570m, TaxRate = 0.0535m, BaseTax = 0m, PropTax = 0.0105m, CarSalesTax = 0.0688m, StandardDeduction = 14575m },
                            new SingleTaxBracket { MinIncome = 32570.01m, MaxIncome = 106990m, TaxRate = 0.068m, BaseTax = 1742.50m, PropTax = 0.0105m, CarSalesTax = 0.0688m, StandardDeduction = 14575m },
                            new SingleTaxBracket { MinIncome = 106990.01m, MaxIncome = 198630m, TaxRate = 0.0785m, BaseTax = 6803.06m, PropTax = 0.0105m, CarSalesTax = 0.0688m, StandardDeduction = 14575m },
                            new SingleTaxBracket { MinIncome = 198630.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0985m, BaseTax = 13996.80m, PropTax = 0.0105m, CarSalesTax = 0.0688m, StandardDeduction = 14575m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 47620m, TaxRate = 0.0535m, BaseTax = 0m, PropTax = 0.0105m, CarSalesTax = 0.0688m, StandardDeduction = 29150m },
                            new MarriedTaxBracket { MinIncome = 47620.01m, MaxIncome = 189180m, TaxRate = 0.068m, BaseTax = 2547.67m, PropTax = 0.0105m, CarSalesTax = 0.0688m, StandardDeduction = 29150m },
                            new MarriedTaxBracket { MinIncome = 189180.01m, MaxIncome = 330410m, TaxRate = 0.0785m, BaseTax = 12173.75m, PropTax = 0.0105m, CarSalesTax = 0.0688m, StandardDeduction = 29150m },
                            new MarriedTaxBracket { MinIncome = 330410.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0985m, BaseTax = 23260.30m, PropTax = 0.0105m, CarSalesTax = 0.0688m, StandardDeduction = 29150m }

                        }
                    }
                },
                {
                    "Mississippi", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 10000m, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0052m, CarSalesTax = 0.05m, StandardDeduction = 2300m },
                            new SingleTaxBracket { MinIncome = 10000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.047m, BaseTax = 0m, PropTax = 0.0052m, CarSalesTax = 0.05m, StandardDeduction = 2300m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 10000m, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0052m, CarSalesTax = 0.05m, StandardDeduction = 4600m },
                            new MarriedTaxBracket { MinIncome = 10000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.047m, BaseTax = 0m, PropTax = 0.0052m, CarSalesTax = 0.05m, StandardDeduction = 4600m }
                        }
                    }
                },
                {
                    "Missouri", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 1313m, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0091m, CarSalesTax = 0.0423m, StandardDeduction = 14600m },
                            new SingleTaxBracket { MinIncome = 1313.01m, MaxIncome = 2626m, TaxRate = 0.02m, BaseTax = 0m, PropTax = 0.0091m, CarSalesTax = 0.0423m, StandardDeduction = 14600m },
                            new SingleTaxBracket { MinIncome = 2626.01m, MaxIncome = 3939m, TaxRate = 0.025m, BaseTax = 26.26m, PropTax = 0.0091m, CarSalesTax = 0.0423m, StandardDeduction = 14600m },
                            new SingleTaxBracket { MinIncome = 3939.01m, MaxIncome = 5252m, TaxRate = 0.03m, BaseTax = 59.08m, PropTax = 0.0091m, CarSalesTax = 0.0423m, StandardDeduction = 14600m },
                            new SingleTaxBracket { MinIncome = 5252.01m, MaxIncome = 6565m, TaxRate = 0.035m, BaseTax = 98.47m, PropTax = 0.0091m, CarSalesTax = 0.0423m, StandardDeduction = 14600m },
                            new SingleTaxBracket { MinIncome = 6565.01m, MaxIncome = 7878m, TaxRate = 0.04m, BaseTax = 144.42m, PropTax = 0.0091m, CarSalesTax = 0.0423m, StandardDeduction = 14600m },
                            new SingleTaxBracket { MinIncome = 7878.01m, MaxIncome = 9191m, TaxRate = 0.045m, BaseTax = 196.94m, PropTax = 0.0091m, CarSalesTax = 0.0423m, StandardDeduction = 14600m },
                            new SingleTaxBracket { MinIncome = 9191.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.048m, BaseTax = 256.02m, PropTax = 0.0091m, CarSalesTax = 0.0423m, StandardDeduction = 14600m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 1313m, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0091m, CarSalesTax = 0.0423m, StandardDeduction = 29200m },
                            new MarriedTaxBracket { MinIncome = 1313.01m, MaxIncome = 2626m, TaxRate = 0.02m, BaseTax = 0m, PropTax = 0.0091m, CarSalesTax = 0.0423m, StandardDeduction = 29200m },
                            new MarriedTaxBracket { MinIncome = 2626.01m, MaxIncome = 3939m, TaxRate = 0.025m, BaseTax = 26.26m, PropTax = 0.0091m, CarSalesTax = 0.0423m, StandardDeduction = 29200m },
                            new MarriedTaxBracket { MinIncome = 3939.01m, MaxIncome = 5252m, TaxRate = 0.03m, BaseTax = 59.08m, PropTax = 0.0091m, CarSalesTax = 0.0423m, StandardDeduction = 29200m },
                            new MarriedTaxBracket { MinIncome = 5252.01m, MaxIncome = 6565m, TaxRate = 0.035m, BaseTax = 98.47m, PropTax = 0.0091m, CarSalesTax = 0.0423m, StandardDeduction = 29200m },
                            new MarriedTaxBracket { MinIncome = 6565.01m, MaxIncome = 7878m, TaxRate = 0.04m, BaseTax = 144.42m, PropTax = 0.0091m, CarSalesTax = 0.0423m, StandardDeduction = 29200m },
                            new MarriedTaxBracket { MinIncome = 7878.01m, MaxIncome = 9191m, TaxRate = 0.045m, BaseTax = 196.94m, PropTax = 0.0091m, CarSalesTax = 0.0423m, StandardDeduction = 29200m },
                            new MarriedTaxBracket { MinIncome = 9191.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.048m, BaseTax = 256.02m, PropTax = 0.0091m, CarSalesTax = 0.0423m, StandardDeduction = 29200m }
                        }
                    }
                },
                {
                    "Montana", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 20500m, TaxRate = 0.047m, BaseTax = 0m, PropTax = 0.0083m, CarSalesTax = 0m, StandardDeduction = 4500m },
                            new SingleTaxBracket { MinIncome = 20500.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.059m, BaseTax = 963.50m, PropTax = 0.0083m, CarSalesTax = 0m, StandardDeduction = 4500m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 20500m, TaxRate = 0.047m, BaseTax = 0m, PropTax = 0.0083m, CarSalesTax = 0m, StandardDeduction = 11500m },
                            new MarriedTaxBracket { MinIncome = 20500.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.059m, BaseTax = 963.50m, PropTax = 0.0083m, CarSalesTax = 0m, StandardDeduction = 11500m }

                        }
                    }
                },
                {
                    "Nebraska", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 2999m, TaxRate = 0.0246m, BaseTax = 0m, PropTax = 0.0176m, CarSalesTax = 0.055m, StandardDeduction = 8350m },
                            new SingleTaxBracket { MinIncome = 2999.01m, MaxIncome = 17999m, TaxRate = 0.0351m, BaseTax = 73.78m, PropTax = 0.0176m, CarSalesTax = 0.055m, StandardDeduction = 8350m },
                            new SingleTaxBracket { MinIncome = 17999.01m, MaxIncome = 28999m, TaxRate = 0.0501m, BaseTax = 600.28m, PropTax = 0.0176m, CarSalesTax = 0.055m, StandardDeduction = 8350m },
                            new SingleTaxBracket { MinIncome = 28999.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.052m, BaseTax = 1151.38m, PropTax = 0.0176m, CarSalesTax = 0.055m, StandardDeduction = 8350m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 2999m, TaxRate = 0.0246m, BaseTax = 0m, PropTax = 0.0176m, CarSalesTax = 0.055m, StandardDeduction = 16700m },
                            new MarriedTaxBracket { MinIncome = 2999.01m, MaxIncome = 17999m, TaxRate = 0.0351m, BaseTax = 73.78m, PropTax = 0.0176m, CarSalesTax = 0.055m, StandardDeduction = 16700m },
                            new MarriedTaxBracket { MinIncome = 17999.01m, MaxIncome = 28999m, TaxRate = 0.0501m, BaseTax = 600.28m, PropTax = 0.0176m, CarSalesTax = 0.055m, StandardDeduction = 16700m },
                            new MarriedTaxBracket { MinIncome = 28999.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.052m, BaseTax = 1151.38m, PropTax = 0.0176m, CarSalesTax = 0.055m, StandardDeduction = 16700m }
                        }
                    }
                },
                {
                    "Nevada", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0084m, CarSalesTax = 0.0685m, StandardDeduction = 0m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0084m, CarSalesTax = 0.0685m, StandardDeduction = 0m }
                        }
                    }
                },
                {
                    "New Hampshire", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0186m, CarSalesTax = 0m, StandardDeduction = 0m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0186m, CarSalesTax = 0m, StandardDeduction = 0m }
                        }
                    }
                },
                {
                    "New Jersey", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 20000m, TaxRate = 0.014m, BaseTax = 0m, PropTax = 0.0189m, CarSalesTax = 0.0663m, StandardDeduction = 1000m },
                            new SingleTaxBracket { MinIncome = 20000.01m, MaxIncome = 35000m, TaxRate = 0.0175m, BaseTax = 280, PropTax = 0.0189m, CarSalesTax = 0.0663m, StandardDeduction = 1000m },
                            new SingleTaxBracket { MinIncome = 35000.01m, MaxIncome = 40000m, TaxRate = 0.035m, BaseTax = 542.50m, PropTax = 0.0189m, CarSalesTax = 0.0663m, StandardDeduction = 1000m },
                            new SingleTaxBracket { MinIncome = 40000.01m, MaxIncome = 75000m, TaxRate = 0.05525m, BaseTax = 717.50m, PropTax = 0.0189m, CarSalesTax = 0.0663m, StandardDeduction = 1000m },
                            new SingleTaxBracket { MinIncome = 75000.01m, MaxIncome = 500000m, TaxRate = 0.0637m, BaseTax = 2651.25m, PropTax = 0.0189m, CarSalesTax = 0.0663m, StandardDeduction = 1000m },
                            new SingleTaxBracket { MinIncome = 500000.01m, MaxIncome = 1000000m, TaxRate = 0.0897m, BaseTax = 29723.75m, PropTax = 0.0189m, CarSalesTax = 0.0663m, StandardDeduction = 1000m },
                            new SingleTaxBracket { MinIncome = 1000000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.1075m, BaseTax = 74573.75m, PropTax = 0.0189m, CarSalesTax = 0.0663m, StandardDeduction = 1000m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 20000m, TaxRate = 0.014m, BaseTax = 0m, PropTax = 0.0189m, CarSalesTax = 0.0663m, StandardDeduction = 2000m },
                            new MarriedTaxBracket { MinIncome = 20000.01m, MaxIncome = 50000m, TaxRate = 0.0175m, BaseTax = 280m, PropTax = 0.0189m, CarSalesTax = 0.0663m, StandardDeduction = 2000m },
                            new MarriedTaxBracket { MinIncome = 50000.01m, MaxIncome = 70000m, TaxRate = 0.0245m, BaseTax = 805m, PropTax = 0.0189m, CarSalesTax = 0.0663m, StandardDeduction = 2000m },
                            new MarriedTaxBracket { MinIncome = 70000.01m, MaxIncome = 80000m, TaxRate = 0.035m, BaseTax = 1295m, PropTax = 0.0189m, CarSalesTax = 0.0663m, StandardDeduction = 2000m },
                            new MarriedTaxBracket { MinIncome = 80000.01m, MaxIncome = 150000m, TaxRate = 0.05525m, BaseTax = 1645m, PropTax = 0.0189m, CarSalesTax = 0.0663m, StandardDeduction = 2000m },
                            new MarriedTaxBracket { MinIncome = 150000.01m, MaxIncome = 500000m, TaxRate = 0.0637m, BaseTax = 5512.50m, PropTax = 0.0189m, CarSalesTax = 0.0663m, StandardDeduction = 2000m },
                            new MarriedTaxBracket { MinIncome = 500000.01m, MaxIncome = 1000000m, TaxRate = 0.0897m, BaseTax = 27807.50m, PropTax = 0.0189m, CarSalesTax = 0.0663m, StandardDeduction = 2000m },
                            new MarriedTaxBracket { MinIncome = 1000000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.1075m, BaseTax = 72657.50m, PropTax = 0.0189m, CarSalesTax = 0.0663m, StandardDeduction = 2000m }
                        }
                    }
                },
                {
                    "New Mexico", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 5500m, TaxRate = 0.017m, BaseTax = 0, PropTax = 0.0055m, CarSalesTax = 0.04m, StandardDeduction = 14600m },
                            new SingleTaxBracket { MinIncome = 5500.01m, MaxIncome = 16500m, TaxRate = 0.032m, BaseTax = 93.50m, PropTax = 0.0055m, CarSalesTax = 0.04m, StandardDeduction = 14600m },
                            new SingleTaxBracket { MinIncome = 16500.01m, MaxIncome = 33500m, TaxRate = 0.043m, BaseTax = 445.50m, PropTax = 0.0055m, CarSalesTax = 0.04m, StandardDeduction = 14600m },
                            new SingleTaxBracket { MinIncome = 33500.01m, MaxIncome = 66500m, TaxRate = 0.047m, BaseTax = 1176.50m, PropTax = 0.0055m, CarSalesTax = 0.04m, StandardDeduction = 14600m },
                            new SingleTaxBracket { MinIncome = 66500.01m, MaxIncome = 210000m, TaxRate = 0.049m, BaseTax = 2727.50m, PropTax = 0.0055m, CarSalesTax = 0.04m, StandardDeduction = 14600m },
                            new SingleTaxBracket { MinIncome = 210000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.059m, BaseTax = 9759m, PropTax = 0.0055m, CarSalesTax = 0.04m, StandardDeduction = 14600m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 8000m, TaxRate = 0.017m, BaseTax = 0m, PropTax = 0.0055m, CarSalesTax = 0.04m, StandardDeduction = 29200m },
                            new MarriedTaxBracket { MinIncome = 8000.01m, MaxIncome = 16000m, TaxRate = 0.032m, BaseTax = 136m, PropTax = 0.0055m, CarSalesTax = 0.04m, StandardDeduction = 29200m },
                            new MarriedTaxBracket { MinIncome = 16000.01m, MaxIncome = 24000m, TaxRate = 0.047m, BaseTax = 392m, PropTax = 0.0055m, CarSalesTax = 0.04m, StandardDeduction = 29200m },
                            new MarriedTaxBracket { MinIncome = 24000.01m, MaxIncome = 315000m, TaxRate = 0.049m, BaseTax = 768m, PropTax = 0.0055m, CarSalesTax = 0.04m, StandardDeduction = 29200m },
                            new MarriedTaxBracket { MinIncome = 315000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.059m, BaseTax = 15027m, PropTax = 0.0055m, CarSalesTax = 0.04m, StandardDeduction = 29200m }
                        }
                    }
                },
                {
                    "New York", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 8500m, TaxRate = 0.04m, BaseTax = 0m, PropTax = 0.0123m, CarSalesTax = 0.04m, StandardDeduction = 8000m },
                            new SingleTaxBracket { MinIncome = 8500.01m, MaxIncome = 11700m, TaxRate = 0.045m, BaseTax = 340m, PropTax = 0.0123m, CarSalesTax = 0.04m, StandardDeduction = 8000m },
                            new SingleTaxBracket { MinIncome = 11700.01m, MaxIncome = 13900m, TaxRate = 0.0525m, BaseTax = 484m, PropTax = 0.0123m, CarSalesTax = 0.04m, StandardDeduction = 8000m },
                            new SingleTaxBracket { MinIncome = 13900.01m, MaxIncome = 21400m, TaxRate = 0.059m, BaseTax = 599.50m, PropTax = 0.0123m, CarSalesTax = 0.04m, StandardDeduction = 8000m },
                            new SingleTaxBracket { MinIncome = 21400.01m, MaxIncome = 80650m, TaxRate = 0.0621m, BaseTax = 1042m, PropTax = 0.0123m, CarSalesTax = 0.04m, StandardDeduction = 8000m },
                            new SingleTaxBracket { MinIncome = 80650.01m, MaxIncome = 215400m, TaxRate = 0.0649m, BaseTax = 4721.42m, PropTax = 0.0123m, CarSalesTax = 0.04m, StandardDeduction = 8000m },
                            new SingleTaxBracket { MinIncome = 215400.01m, MaxIncome = 1077550m, TaxRate = 0.0685m, BaseTax = 13466.69m, PropTax = 0.0123m, CarSalesTax = 0.04m, StandardDeduction = 8000m },
                            new SingleTaxBracket { MinIncome = 1077550.01m, MaxIncome = 5000000m, TaxRate = 0.0965m, BaseTax = 72523.96m, PropTax = 0.0123m, CarSalesTax = 0.04m, StandardDeduction = 8000m },
                            new SingleTaxBracket { MinIncome = 5000000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.103m, BaseTax = 451040.38m, PropTax = 0.0123m, CarSalesTax = 0.04m, StandardDeduction = 8000m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 17150m, TaxRate = 0.04m, BaseTax = 0m, PropTax = 0.0123m, CarSalesTax = 0.04m, StandardDeduction = 16050m },
                            new MarriedTaxBracket { MinIncome = 17150.01m, MaxIncome = 23600m, TaxRate = 0.045m, BaseTax = 686m, PropTax = 0.0123m, CarSalesTax = 0.04m, StandardDeduction = 16050m },
                            new MarriedTaxBracket { MinIncome = 23600.01m, MaxIncome = 27900m, TaxRate = 0.0525m, BaseTax = 976m, PropTax = 0.0123m, CarSalesTax = 0.04m, StandardDeduction = 16050m },
                            new MarriedTaxBracket { MinIncome = 27900.01m, MaxIncome = 161550m, TaxRate = 0.055m, BaseTax = 1202m, PropTax = 0.0123m, CarSalesTax = 0.04m, StandardDeduction = 16050m },
                            new MarriedTaxBracket { MinIncome = 161550.01m, MaxIncome = 323200m, TaxRate = 0.06m, BaseTax = 8553m, PropTax = 0.0123m, CarSalesTax = 0.04m, StandardDeduction = 16050m },
                            new MarriedTaxBracket { MinIncome = 323200.01m, MaxIncome = 2155350m, TaxRate = 0.0685m, BaseTax = 18252m, PropTax = 0.0123m, CarSalesTax = 0.04m, StandardDeduction = 16050m },
                            new MarriedTaxBracket { MinIncome = 2155350.01m, MaxIncome = 5000000m, TaxRate = 0.0965m, BaseTax = 143754m, PropTax = 0.0123m, CarSalesTax = 0.04m, StandardDeduction = 16050m },
                            new MarriedTaxBracket { MinIncome = 5000000.01m, MaxIncome = 25000000m, TaxRate = 0.103m, BaseTax = 418263m, PropTax = 0.0123m, CarSalesTax = 0.04m, StandardDeduction = 16050m },
                            new MarriedTaxBracket { MinIncome = 25000000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.109m, BaseTax = 2478263m, PropTax = 0.0123m, CarSalesTax = 0.04m, StandardDeduction = 16050m }
                        }
                    }
                },
                {
                    "North Carolina", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.0425m, BaseTax = 0m, PropTax = 0.0078m, CarSalesTax = 0.03m, StandardDeduction = 12750m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.0425m, BaseTax = 0m, PropTax = 0.0078m, CarSalesTax = 0.03m, StandardDeduction = 25500m }
                        }
                    }
                },
                {
                    "North Dakota", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 44725m, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0142m, CarSalesTax = 0.05m, StandardDeduction = 13850m },
                            new SingleTaxBracket { MinIncome = 44725.01m, MaxIncome = 225975m, TaxRate = 0.0195m, BaseTax = 0m, PropTax = 0.0142m, CarSalesTax = 0.05m, StandardDeduction = 13850m },
                            new SingleTaxBracket { MinIncome = 225975.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.025m, BaseTax = 3534.37m, PropTax = 0.0142m, CarSalesTax = 0.05m, StandardDeduction = 13850m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 78775m, TaxRate = 0.0m, BaseTax = 0m, PropTax = 0.0142m, CarSalesTax = 0.05m, StandardDeduction = 27700m },
                            new MarriedTaxBracket { MinIncome = 78775.01m, MaxIncome = 289975m, TaxRate = 0.0195m, BaseTax = 0m, PropTax = 0.0142m, CarSalesTax = 0.05m, StandardDeduction = 27700m },
                            new MarriedTaxBracket { MinIncome = 289975.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.025m, BaseTax = 4118.40m, PropTax = 0.0142m, CarSalesTax = 0.05m, StandardDeduction = 27700m }
                        }
                    }
                },
                {
                    "Ohio", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 26050m, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0136m, CarSalesTax = 0.0575m, StandardDeduction = 2400m },
                            new SingleTaxBracket { MinIncome = 26050.01m, MaxIncome = 100000m, TaxRate = 0.0275m, BaseTax = 360.69m, PropTax = 0.0136m, CarSalesTax = 0.0575m, StandardDeduction = 2400m },
                            new SingleTaxBracket { MinIncome = 100000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.03125m, BaseTax = 2394.32m, PropTax = 0.0136m, CarSalesTax = 0.0575m, StandardDeduction = 2400m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 26050m, TaxRate = 0.0m, BaseTax = 0m, PropTax = 0.0136m, CarSalesTax = 0.0575m, StandardDeduction = 4800m },
                            new MarriedTaxBracket { MinIncome = 26050.01m, MaxIncome = 100000m, TaxRate = 0.0275m, BaseTax = 360.69m, PropTax = 0.0136m, CarSalesTax = 0.0575m, StandardDeduction = 4800m },
                            new MarriedTaxBracket { MinIncome = 100000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.035m, BaseTax = 2394.32m, PropTax = 0.0136m, CarSalesTax = 0.0575m, StandardDeduction = 4800m }
                        }
                    }
                },
                {
                    "Oklahoma", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 1000m, TaxRate = 0.0025m, BaseTax = 0m, PropTax = 0.0074m, CarSalesTax = 0.045m, StandardDeduction = 6350m },
                            new SingleTaxBracket { MinIncome = 1000.01m, MaxIncome = 2500m, TaxRate = 0.0075m, BaseTax = 2.50m, PropTax = 0.0074m, CarSalesTax = 0.045m, StandardDeduction = 6350m },
                            new SingleTaxBracket { MinIncome = 2500.01m, MaxIncome = 3750m, TaxRate = 0.0175m, BaseTax = 13.75m, PropTax = 0.0074m, CarSalesTax = 0.045m, StandardDeduction = 6350m },
                            new SingleTaxBracket { MinIncome = 3750.01m, MaxIncome = 4900m, TaxRate = 0.0275m, BaseTax = 35.62m, PropTax = 0.0074m, CarSalesTax = 0.045m, StandardDeduction = 6350m },
                            new SingleTaxBracket { MinIncome = 4900.01m, MaxIncome = 7200m, TaxRate = 0.0375m, BaseTax = 67.24m, PropTax = 0.0074m, CarSalesTax = 0.045m, StandardDeduction = 6350m },
                            new SingleTaxBracket { MinIncome = 7200.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0475m, BaseTax = 153.49m, PropTax = 0.0074m, CarSalesTax = 0.045m, StandardDeduction = 6350m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 2000m, TaxRate = 0.0025m, BaseTax = 0m, PropTax = 0.0047m, CarSalesTax = 0.045m, StandardDeduction = 12700m },
                            new MarriedTaxBracket { MinIncome = 2000.01m, MaxIncome = 5000m, TaxRate = 0.0075m, BaseTax = 5m, PropTax = 0.0047m, CarSalesTax = 0.045m, StandardDeduction = 12700m },
                            new MarriedTaxBracket { MinIncome = 5000.01m, MaxIncome = 7500m, TaxRate = 0.0175m, BaseTax = 27.5m, PropTax = 0.0047m, CarSalesTax = 0.045m, StandardDeduction = 12700m },
                            new MarriedTaxBracket { MinIncome = 7500.01m, MaxIncome = 9800m, TaxRate = 0.0275m, BaseTax = 71.25m, PropTax = 0.0047m, CarSalesTax = 0.045m, StandardDeduction = 12700m },
                            new MarriedTaxBracket { MinIncome = 9800.01m, MaxIncome = 14400m, TaxRate = 0.0375m, BaseTax = 134.5m, PropTax = 0.0047m, CarSalesTax = 0.045m, StandardDeduction = 12700m },
                            new MarriedTaxBracket { MinIncome = 14400.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0475m, BaseTax = 307m, PropTax = 0.0047m, CarSalesTax = 0.045m, StandardDeduction = 12700m }
                        }
                    }
                },
                {
                    "Oregon", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 4300m, TaxRate = 0.0475m, BaseTax = 0m, PropTax = 0.0087m, CarSalesTax = 0m, StandardDeduction = 2745m },
                            new SingleTaxBracket { MinIncome = 4300.01m, MaxIncome = 10750m, TaxRate = 0.0675m, BaseTax = 204.25m, PropTax = 0.0087m, CarSalesTax = 0m, StandardDeduction = 2745m },
                            new SingleTaxBracket { MinIncome = 10750.01m, MaxIncome = 125000m, TaxRate = 0.0875m, BaseTax = 639.62m, PropTax = 0.0087m, CarSalesTax = 0m, StandardDeduction = 2745m },
                            new SingleTaxBracket { MinIncome = 125000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.099m, BaseTax = 10636.49m, PropTax = 0.0087m, CarSalesTax = 0m, StandardDeduction = 2745m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 8600m, TaxRate = 0.0475m, BaseTax = 0m, PropTax = 0.0087m, CarSalesTax = 0m, StandardDeduction = 5495m },
                            new MarriedTaxBracket { MinIncome = 8600.01m, MaxIncome = 21500m, TaxRate = 0.0675m, BaseTax = 204.50m, PropTax = 0.0087m, CarSalesTax = 0m, StandardDeduction = 5495m },
                            new MarriedTaxBracket { MinIncome = 21500.01m, MaxIncome = 250000m, TaxRate = 0.0875m, BaseTax = 639.50m, PropTax = 0.0087m, CarSalesTax = 0m, StandardDeduction = 5495m },
                            new MarriedTaxBracket { MinIncome = 250000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.099m, BaseTax = 10636.50m, PropTax = 0.0087m, CarSalesTax = 0m, StandardDeduction = 5495m }
                        }
                    }
                },
                {
                    "Pennsylvania", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.0307m, BaseTax = 0m, PropTax = 0.0135m, CarSalesTax = 0.06m, StandardDeduction = 0m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.0307m, BaseTax = 0m, PropTax = 0.0135m, CarSalesTax = 0.06m, StandardDeduction = 0m }
                        }
                    }
                },
                {
                    "Rhode Island", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 79900m, TaxRate = 0.0375m, BaseTax = 0m, PropTax = 0.0135m, CarSalesTax = 0.07m, StandardDeduction = 10550m },
                            new SingleTaxBracket { MinIncome = 79900.01m, MaxIncome = 181650m, TaxRate = 0.0475m, BaseTax = 2996.25m, PropTax = 0.0135m, CarSalesTax = 0.07m, StandardDeduction = 10550m },
                            new SingleTaxBracket { MinIncome = 181650.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0599m, BaseTax = 7829.37m, PropTax = 0.0135m, CarSalesTax = 0.07m, StandardDeduction = 10550m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 77450m, TaxRate = 0.0375m, BaseTax = 0m, PropTax = 0.0135m, CarSalesTax = 0.07m, StandardDeduction = 21150m },
                            new MarriedTaxBracket { MinIncome = 77450.01m, MaxIncome = 176050m, TaxRate = 0.0475m, BaseTax = 2904.38m, PropTax = 0.0135m, CarSalesTax = 0.07m, StandardDeduction = 21150m },
                            new MarriedTaxBracket { MinIncome = 176050.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0599m, BaseTax = 7587.88m, PropTax = 0.0135m, CarSalesTax = 0.07m, StandardDeduction = 21150m }
                        }
                    }
                },
                {
                    "South Carolina", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 3560m, TaxRate = 0m, BaseTax = 0m, PropTax = 0.05m, CarSalesTax = 0.05m, StandardDeduction = 0m },
                            new SingleTaxBracket { MinIncome = 3560.01m, MaxIncome = 17830m, TaxRate = 0.03m, BaseTax = 0, PropTax = 0.05m, CarSalesTax = 0.05m, StandardDeduction = 0m },
                            new SingleTaxBracket { MinIncome = 17830.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.062m, BaseTax = 428.10m, PropTax = 0.05m, CarSalesTax = 0.05m, StandardDeduction = 0m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 3460m, TaxRate = 0.0m, BaseTax = 0m, PropTax = 0.05m, CarSalesTax = 0.05m, StandardDeduction = 0m },
                            new MarriedTaxBracket { MinIncome = 3460.01m, MaxIncome = 17330m, TaxRate = 0.03m, BaseTax = 0m, PropTax = 0.05m, CarSalesTax = 0.05m, StandardDeduction = 0m },
                            new MarriedTaxBracket { MinIncome = 17330.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.062m, BaseTax = 0m, PropTax = 0.05m, CarSalesTax = 0.05m, StandardDeduction = 0m }
                        }
                    }
                },
                {
                    "South Dakota", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0128m, CarSalesTax = 0.04m, StandardDeduction = 0m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0128m, CarSalesTax = 0.04m, StandardDeduction = 0m }

                        }
                    }
                },
                {
                    "Tennessee", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0068m, CarSalesTax = 0.07m, StandardDeduction = 0m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.0m, BaseTax = 0m, PropTax = 0.0049m, CarSalesTax = 0.07m, StandardDeduction = 0m }
                        }
                    }
                },
                {
                    "Texas", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0181m, CarSalesTax = 0.0625m, StandardDeduction = 0m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.0m, BaseTax = 0m, PropTax = 0.0181m, CarSalesTax = 0.0625m, StandardDeduction = 0m }
                        }
                    }
                },
                {
                    "Utah", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.045m, BaseTax = 0m, PropTax = 0.006m, CarSalesTax = 0.0696m, StandardDeduction = 0m },
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0.045m, BaseTax = 0m, PropTax = 0.006m, CarSalesTax = 0.0696m, StandardDeduction = 0m },

                        }
                    }
                },
                {
                    "Vermont", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 47900m, TaxRate = 0.0335m, BaseTax = 0m, PropTax = 0.0159m, CarSalesTax = 0.06m, StandardDeduction = 4300m },
                            new SingleTaxBracket { MinIncome = 47900.01m, MaxIncome = 116000m, TaxRate = 0.066m, BaseTax = 1604.65m, PropTax = 0.0159m, CarSalesTax = 0.06m, StandardDeduction = 4300m },
                            new SingleTaxBracket { MinIncome = 116000.01m, MaxIncome = 242000m, TaxRate = 0.076m, BaseTax = 6099.25m, PropTax = 0.0159m, CarSalesTax = 0.06m, StandardDeduction = 4300m },
                            new SingleTaxBracket { MinIncome = 242000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0875m, BaseTax = 15675.25m, PropTax = 0.0159m, CarSalesTax = 0.06m, StandardDeduction = 4300m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 79950m, TaxRate = 0.0335m, BaseTax = 0m, PropTax = 0.0159m, CarSalesTax = 0.06m, StandardDeduction = 8600m },
                            new MarriedTaxBracket { MinIncome = 79950.01m, MaxIncome = 193300m, TaxRate = 0.066m, BaseTax = 2678m, PropTax = 0.0159m, CarSalesTax = 0.06m, StandardDeduction = 8600m },
                            new MarriedTaxBracket { MinIncome = 193300.01m, MaxIncome = 294600m, TaxRate = 0.076m, BaseTax = 11666m, PropTax = 0.0159m, CarSalesTax = 0.06m, StandardDeduction = 8600m },
                            new MarriedTaxBracket { MinIncome = 294600.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0875m, BaseTax = 17596m, PropTax = 0.0159m, CarSalesTax = 0.06m, StandardDeduction = 8600m }
                        }
                    }
                },
                {
                    "Virginia", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 3000m, TaxRate = 0.02m, BaseTax = 0m, PropTax = 0.0074m, CarSalesTax = 0.0415m, StandardDeduction = 8500m },
                            new SingleTaxBracket { MinIncome = 3000.01m, MaxIncome = 5000m, TaxRate = 0.03m, BaseTax = 60m, PropTax = 0.0074m, CarSalesTax = 0.0415m, StandardDeduction = 8500m },
                            new SingleTaxBracket { MinIncome = 5000.01m, MaxIncome = 17000m, TaxRate = 0.05m, BaseTax = 120m, PropTax = 0.0074m, CarSalesTax = 0.0415m, StandardDeduction = 8500m },
                            new SingleTaxBracket { MinIncome = 17000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0575m, BaseTax = 720m, PropTax = 0.0074m, CarSalesTax = 0.0415m, StandardDeduction = 8500m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 3000m, TaxRate = 0.02m, BaseTax = 0m, PropTax = 0.0074m, CarSalesTax = 0.06m, StandardDeduction = 17000m },
                            new MarriedTaxBracket { MinIncome = 3000.01m, MaxIncome = 5000m, TaxRate = 0.03m, BaseTax = 60m, PropTax = 0.0074m, CarSalesTax = 0.06m, StandardDeduction = 17000m },
                            new MarriedTaxBracket { MinIncome = 5000.01m, MaxIncome = 17000m, TaxRate = 0.05m, BaseTax = 120m, PropTax = 0.0074m, CarSalesTax = 0.06m, StandardDeduction = 17000m },
                            new MarriedTaxBracket { MinIncome = 17000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0575m, BaseTax = 720m, PropTax = 0.0074m, CarSalesTax = 0.06m, StandardDeduction = 17000m }
                        }
                    }
                },
                {
                    "Washington", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0092m, CarSalesTax = 0.068m, StandardDeduction = 0m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0092m, CarSalesTax = 0.068m, StandardDeduction = 0m }

                        }
                    }
                },
                {
                    "West Virginia", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 10000m, TaxRate = 0.0222m, BaseTax = 0m, PropTax = 0.0049m, CarSalesTax = 0.06m, StandardDeduction = 2000m },
                            new SingleTaxBracket { MinIncome = 10000.01m, MaxIncome = 25000m, TaxRate = 0.0296m, BaseTax = 222m, PropTax = 0.0049m, CarSalesTax = 0.06m, StandardDeduction = 2000m },
                            new SingleTaxBracket { MinIncome = 25000.01m, MaxIncome = 40000m, TaxRate = 0.0333m, BaseTax = 666m, PropTax = 0.0049m, CarSalesTax = 0.06m, StandardDeduction = 2000m },
                            new SingleTaxBracket { MinIncome = 40000.01m, MaxIncome = 60000m, TaxRate = 0.0444m, BaseTax = 1165.50m, PropTax = 0.0049m, CarSalesTax = 0.06m, StandardDeduction = 2000m },
                            new SingleTaxBracket { MinIncome = 60000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0482m, BaseTax = 2053.50m, PropTax = 0.0049m, CarSalesTax = 0.06m, StandardDeduction = 2000m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 10000m, TaxRate = 0.0236m, BaseTax = 0m, PropTax = 0.0049m, CarSalesTax = 0.06m, StandardDeduction = 4000m },
                            new MarriedTaxBracket { MinIncome = 10000.01m, MaxIncome = 25000m, TaxRate = 0.0315m, BaseTax = 236m, PropTax = 0.0049m, CarSalesTax = 0.06m, StandardDeduction = 4000m },
                            new MarriedTaxBracket { MinIncome = 25000.01m, MaxIncome = 40000m, TaxRate = 0.0354m, BaseTax = 472m, PropTax = 0.0049m, CarSalesTax = 0.06m, StandardDeduction = 4000m },
                            new MarriedTaxBracket { MinIncome = 40000.01m, MaxIncome = 60000m, TaxRate = 0.0472m, BaseTax = 944m, PropTax = 0.0049m, CarSalesTax = 0.06m, StandardDeduction = 4000m },
                            new MarriedTaxBracket { MinIncome = 60000.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0512m, BaseTax = 1728m, PropTax = 0.0049m, CarSalesTax = 0.06m, StandardDeduction = 4000m }
                        }
                    }
                },
                {
                    "Wisconsin", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = 14680m, TaxRate = 0.035m, BaseTax = 0m, PropTax = 0.0176m, CarSalesTax = 0.05m, StandardDeduction = 9930m },
                            new SingleTaxBracket { MinIncome = 14680.01m, MaxIncome = 29370m, TaxRate = 0.044m, BaseTax = 513.80m, PropTax = 0.0176m, CarSalesTax = 0.05m, StandardDeduction = 9930m },
                            new SingleTaxBracket { MinIncome = 29370.01m, MaxIncome = 323290m, TaxRate = 0.053m, BaseTax = 1160.16m, PropTax = 0.0176m, CarSalesTax = 0.05m, StandardDeduction = 9930m },
                            new SingleTaxBracket { MinIncome = 323290.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0765m, BaseTax = 2032.51m, PropTax = 0.0176m, CarSalesTax = 0.05m, StandardDeduction = 9930m }

                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = 19090m, TaxRate = 0.035m, BaseTax = 0m, PropTax = 0.0176m, CarSalesTax = 0.05m, StandardDeduction = 17880m },
                            new MarriedTaxBracket { MinIncome = 19090.01m, MaxIncome = 38190m, TaxRate = 0.044m, BaseTax = 667.15m, PropTax = 0.0176m, CarSalesTax = 0.05m, StandardDeduction = 17880m },
                            new MarriedTaxBracket { MinIncome = 38190.01m, MaxIncome = 420420m, TaxRate = 0.053m, BaseTax = 1320.35m, PropTax = 0.0176m, CarSalesTax = 0.05m, StandardDeduction = 17880m },
                            new MarriedTaxBracket { MinIncome = 420420.01m, MaxIncome = decimal.MaxValue, TaxRate = 0.0765m, BaseTax = 21228.35m, PropTax = 0.0176m, CarSalesTax = 0.05m, StandardDeduction = 17880m }
                        }
                    }
                },
                {
                    "Wyoming", new StateTaxInfo
                    {
                        SingleBrackets = new List<SingleTaxBracket>
                        {
                            new SingleTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0058m, CarSalesTax = 0.04m, StandardDeduction = 0m }
                        },
                        MarriedBrackets = new List<MarriedTaxBracket>
                        {
                            new MarriedTaxBracket { MinIncome = 0m, MaxIncome = decimal.MaxValue, TaxRate = 0m, BaseTax = 0m, PropTax = 0.0058m, CarSalesTax = 0.04m, StandardDeduction = 0m }
                        }
                    }
                }
            };
        }

        private void FinApp_Load(object sender, EventArgs e)
        {
            // Change these placeholders to whatever you want
            SetupPlaceholder(needsBudTxt, "needs budget (%)");
            SetupPlaceholder(wantsBudTxt, "wants budget (%)");
            SetupPlaceholder(savingsBudTxt, "savings budget (%)");
            SetupPlaceholder(mortgageMonths, "Months");
            SetupPlaceholder(mortgageDP, "Down Payment ($)");
            SetupPlaceholder(mortgageAPR, "APR");
            SetupPlaceholder(carMonths, "Months");
            SetupPlaceholder(carAPR, "APR");
            SetupPlaceholder(carDP, "Down Payment ($)");
            SetupPlaceholder(retireCurrAge, "Current Age");
            SetupPlaceholder(retireAge, "Retirement Age");
            SetupPlaceholder(retireCurrentAcc, "Current Savings");
        }

        // Setup a single TextBox to use placeholder + shared Enter/Leave handlers
        private void SetupPlaceholder(Control control, string placeholder)
        {
            if (control is System.Windows.Forms.TextBox tb)
            {
                tb.Tag = placeholder;        // store placeholder in case we need to put it back
                tb.Text = placeholder;       // show placeholder text 
                tb.Enter -= TextBox_Enter;   
                tb.Leave -= TextBox_Leave;
                tb.Enter += TextBox_Enter;
                tb.Leave += TextBox_Leave;
            }
            else
            {

            }
        }

        // On click inside of box,  if placeholder is showing, clear it.
        // Otherwise select all text so typing replaces it.
        private void TextBox_Enter(object sender, EventArgs e)
        {
            if (sender is System.Windows.Forms.TextBox tb)
            {
                 string placeholder = tb.Tag as string ?? "";

                 // If placeholder is showing, clear it
                 if (tb.Text == placeholder)
                 {
                     tb.Text = "";
                 }
                 else
                 {
                     tb.BeginInvoke((Action)(() => tb.SelectAll()));
                 }
            }
        }

        // When leaving: if empty, restore placeholder
        private void TextBox_Leave(object sender, EventArgs e)
        {
            if (sender is System.Windows.Forms.TextBox tb)
            {
                string placeholder = tb.Tag as string ?? "";

                if (string.IsNullOrWhiteSpace(tb.Text))
                {
                    tb.Text = placeholder;
                }
            }
        }

        private void CalcBtn_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (FedCbox.SelectedItem == null)
            {
                MessageBox.Show("Please select a filing type.");
                return;
            }
            string selectedFileType = FedCbox.SelectedItem.ToString();
            if (!FedTaxInfos.ContainsKey(selectedFileType))
            {
                MessageBox.Show("Selected type is not yet supported.");
                return;
            }

            if (StateCbox.SelectedItem == null)
            {
                MessageBox.Show("Please select a state.");
                return;
            }

            string selectedState = StateCbox.SelectedItem.ToString();
            if (!stateTaxInfos.ContainsKey(selectedState))
            {
                MessageBox.Show("Selected state is not supported.");
                return;
            }

            if (!decimal.TryParse(needsBudTxt.Text, out Needs))
            {
                MessageBox.Show("Please enter a number in the needs budget box. Additionally, ensure there is not a % sign in this box.");
                return;
            }
            if (!decimal.TryParse(wantsBudTxt.Text, out Wants))
            {
                MessageBox.Show("Please enter a numebr in the wants budget box. Additionally, ensure there is not a % sign in this box.");
                return;
            }
            if (!decimal.TryParse(savingsBudTxt.Text, out Savings))
            {
                MessageBox.Show("Please enter a number in the savings budget box. Additionally, ensure there is not a % sign in this box.");
                return;
            }
            if ((Needs + Wants + Savings != 100))
            {
                MessageBox.Show("Please ensure the 3 budgeting textboxes equal 100.0");
                return;
            }
            if (!decimal.TryParse(GrossIncTxtBox.Text, out GrossInc) || GrossInc <= 7.25m)
            {
                MessageBox.Show("Income must be higher than or equal to the federal miminum wage (7.25/hr)");
                return;
            }

            // Calculate annual income and taxes
            switch (paydayFrequency.SelectedItem) //all these assume 40 hours a week for 52 weeks
            {
                case "Hourly":
                    AnnualGrossIncome = GrossInc * 2080;
                    if (AnnualGrossIncome > 10000000)
                    {
                        MessageBox.Show("Income cannot exceed 100 million dollars a year");
                        return;
                    }
                    else if (AnnualGrossIncome < 15080)
                    {
                        MessageBox.Show("Income must be higher than or equal to the federal minimum wage working full time. (15080/year)");
                        return;
                    }
                        break;

                case "Daily":
                    AnnualGrossIncome = GrossInc * 260;
                    if (AnnualGrossIncome > 10000000)
                    {
                        MessageBox.Show("Income cannot exceed 100 million dollars a year");
                        return;
                    }
                    else if (AnnualGrossIncome < 15080)
                    {
                        MessageBox.Show("Income must be higher than or equal to the federal minimum wage working full time. (15080/year)");
                        return;
                    }
                    break;

                case "Weekly":
                    AnnualGrossIncome = GrossInc * 52;
                    if (AnnualGrossIncome > 10000000)
                    {
                        MessageBox.Show("Income cannot exceed 100 million dollars a year");
                        return;
                    }
                    else if (AnnualGrossIncome < 15080)
                    {
                        MessageBox.Show("Income must be higher than or equal to the federal minimum wage working full time. (15080/year)");
                        return;
                    }
                    break;

                case "Bi-Weekly":
                    AnnualGrossIncome = GrossInc * 26;
                    if (AnnualGrossIncome > 10000000)
                    {
                        MessageBox.Show("Income cannot exceed 100 million dollars a year");
                        return;
                    }
                    else if (AnnualGrossIncome < 15080)
                    {
                        MessageBox.Show("Income must be higher than or equal to the federal minimum wage working full time. (15080/year)");
                        return;
                    }
                    break;

                case "Monthly":
                    AnnualGrossIncome = GrossInc * 12;
                    if (AnnualGrossIncome > 100000000)
                    {
                        MessageBox.Show("Income cannot exceed 100 million dollars a year");
                        return;
                    }
                    else if (AnnualGrossIncome < 15080)
                    {
                        MessageBox.Show("Income must be higher than or equal to the federal minimum wage working full time. (15080/year)");
                        return;
                    }
                    break;

                case "Yearly":
                    AnnualGrossIncome = GrossInc;
                    if (AnnualGrossIncome > 10000000)
                    {
                        MessageBox.Show("Income cannot exceed 100 million dollars a year");
                        return;
                    }
                    else if (AnnualGrossIncome < 15080)
                    {
                        MessageBox.Show("Income must be higher than or equal to the federal minimum wage working full time. (15080/year)");
                        return;
                    }
                    break;

                default:
                    MessageBox.Show("Pay frequency not found.");
                    return;
            }

            //home loan length validation
            if (!decimal.TryParse(mortgageMonths.Text, out homeLoanLength))
            {
                MessageBox.Show("Enter a valid home loan length");
                return;
            }
            if (homeLoanLength < 120 || homeLoanLength > 360)
            {
                MessageBox.Show("Home loan lenth must be between 120 months and 360 months.");
                return;
            }

            //home loan down payment validation
            if (!decimal.TryParse(mortgageDP.Text, out homeLoanDP))
            {
                MessageBox.Show("Enter a valid home loan down payment");
                return;
            }
            if (homeLoanDP < 0 || homeLoanDP > (AnnualGrossIncome * 3))
            {
                MessageBox.Show("Home loan downpayment must be between 0 and 3x your annual net income");
                return;
            }

            //home loan rate validation
            if (!decimal.TryParse(mortgageAPR.Text, out homeLoanRate))
            {
                MessageBox.Show("Enter a valid home loan APR.");
                return;
            }
            if (homeLoanRate < 3 || homeLoanRate > 10)
            {
                MessageBox.Show("Home loan rate must be between 3.0 and 10");
                return;
            }
            homeLoanRate = (homeLoanRate / 100) / 12; //dec format then monthly

            //car loan length validation
            if (!decimal.TryParse(carMonths.Text, out carLoanLength))
            {
                MessageBox.Show("Enter a valid car loan length.");
                return;
            }
            if (carLoanLength < 12 || carLoanLength > 72)
            {
                MessageBox.Show("car loan length must be between 12 and 72 months");
                return;
            }

            //car loan down payment validation
            if (!decimal.TryParse(carDP.Text, out carLoanDP))
            {
                MessageBox.Show("Enter a valid car loan down payment.");
                return;
            }
            if (carLoanDP < 0 || carLoanDP > AnnualGrossIncome)
            {
                MessageBox.Show("car loan down payment must be between 0 and your gross annual income");
                return;
            }

            //car loan APR validation
            if (!decimal.TryParse(carAPR.Text, out carLoanRate))
            {
                MessageBox.Show("Enter a valid car loan APR.");
                return;
            }
            if (carLoanRate < 0.1m || carLoanRate > 100)
            {
                MessageBox.Show("car loan rate must be between 0.1 and 100");
                return;
            }
            carLoanRate = (carLoanRate / 100) / 12; //decimal format then monthly

            //retirement validation
            if (!int.TryParse(retireCurrAge.Text, out currAge))
            {
                MessageBox.Show("Enter a valid Age");
                return;
            }
            if (currAge < 0 || currAge > 99)
            {
                MessageBox.Show("current age must be between 0 and 99");
                return;
            }

            if (!int.TryParse(retireAge.Text, out retireEndAge))
            {
                MessageBox.Show("Enter a valid retirement age");
                return;
            }
            if (retireEndAge < 1 || retireEndAge > 100)
            {
                MessageBox.Show("Your desired retirement age must be between 1 and 100");
                return;
            }

            if (!decimal.TryParse(retireCurrentAcc.Text, out currRetireAcc))
            {
                MessageBox.Show("Enter a valid retirement account balance");
                return;
            }
            if (currRetireAcc < 0 || currRetireAcc > 100000000)
            {
                MessageBox.Show("Your current retirement account balance must be between 0 and 100 million");
                return;
            }

            // Cumulative federal tax calculation
            FedTax = 0m;
            FedTaxInfo selectedFedInfo = FedTaxInfos[selectedFileType];
            bool FedBracketFound = false;
            //make fed and state tax class that uses a file reading to set brackets, also does the checking for proper bracket
            foreach (var bracket in selectedFedInfo.Brackets)
            {
                decimal TaxableInc = AnnualGrossIncome - bracket.StandardDeduction;
                if (TaxableInc < 0)
                {
                    FedTax = 0;
                    FedBracketFound = true;
                    break;
                }
                if (TaxableInc >= bracket.MinIncome && TaxableInc <= bracket.MaxIncome && TaxableInc > 0)
                {
                    FedTax = (TaxableInc - bracket.MinIncome) * bracket.TaxRate + bracket.BaseTax;
                    FedBracketFound = true;
                    break;
                }
            }
            if (!FedBracketFound)
            {
                MessageBox.Show("Calculatory error at federal tax calculation. Needs solution.");
                return;
            }

            bool StateBracketFound = false;
            // State tax calculation
            StateTax = 0m;
            StateTaxInfo selectedStateInfo = stateTaxInfos[selectedState];
            string selectedStateFile = FedCbox.Text;
            if (selectedStateFile == "Single")
            {
                foreach (var bracket in selectedStateInfo.SingleBrackets)
                {
                    decimal TaxableInc = AnnualGrossIncome - bracket.StandardDeduction;
                    if (TaxableInc < 0)
                    {
                        FedTax = 0;
                        StateBracketFound = true;
                        break;
                    }
                    if (TaxableInc >= bracket.MinIncome && TaxableInc <= bracket.MaxIncome && TaxableInc > 0)
                    {
                        StateTax = (TaxableInc - bracket.MinIncome) * bracket.TaxRate + bracket.BaseTax;
                        StateBracketFound = true;
                        break;
                    }
                }
            }
            else if (selectedStateFile == "Married Filing Jointly")
            {
                foreach (var bracket in selectedStateInfo.MarriedBrackets)
                {
                    decimal TaxableInc = AnnualGrossIncome - bracket.StandardDeduction;
                    if (TaxableInc < 0)
                    {
                        FedTax = 0;
                        StateBracketFound = true;
                        break;
                    }
                    if (TaxableInc >= bracket.MinIncome && TaxableInc <= bracket.MaxIncome && TaxableInc > 0)
                    {
                        StateTax = (TaxableInc - bracket.MinIncome) * bracket.TaxRate + bracket.BaseTax;
                        StateBracketFound = true;
                        break;
                    }
                }
            }
            if (!StateBracketFound)
            {
                MessageBox.Show("Calculatory error at state tax calculation. Needs solution.");
                return;
            }

            AnnualNetIncome = AnnualGrossIncome - (FedTax + StateTax);
            //annual needs,wants,savings
            Needs = AnnualNetIncome * (Needs / 100);
            Wants = AnnualNetIncome * (Wants / 100);
            Savings = AnnualNetIncome * (Savings / 100);

            decimal PropertyTax = 0;
            decimal CarSalesTax = 0;
            if (selectedStateFile == "Single")
            {
                if (stateTaxInfos.TryGetValue(selectedState, out StateTaxInfo info))
                {
                    PropertyTax = info.SingleBrackets[0].PropTax;
                    CarSalesTax = info.SingleBrackets[0].CarSalesTax;
                }
            }
            if (selectedStateFile == "Married Filing Jointly")
            {
                if (stateTaxInfos.TryGetValue(selectedState, out StateTaxInfo info))
                {
                    PropertyTax = info.MarriedBrackets[0].PropTax;
                    CarSalesTax = info.MarriedBrackets[0].CarSalesTax;
                }
            }


            //make budget calculations to use percentages. 
            //general calculations
            Investments = Savings / 12;
            LeftoverMoney = Wants / 12;
            if (selectedFileType == "Married Filing Jointly") //doubles gas because 2 people need gas now.
            {
                Needs = (Needs / 12) - 1012; //150 for general home needs, 400 for gas, 462 for utilities monthly.
            }
            else
            {
                Needs = (Needs / 12) - 812; //150 for general home needs, 200 for gas, 462 for utilities monthly.
            }

            decimal diff;
            int loopCount = 0;
            decimal mortgagePct = 0.75m; //starting percentage of Needs allocated to mortgage
            //mortgage is hitting insane numbers, needs fixed
            do
            {
                //allocate needs budget between home and car
                decimal mortgage = Needs * mortgagePct;
                decimal carPayment = Needs * 0.25m;

                // home calculations 
                decimal homeValue = CalculateHomeValue(mortgage, homeLoanRate, homeLoanLength, homeLoanDP);
                decimal propertyTaxMonthly = homeValue * (PropertyTax / 12m) / 12m;

                if (homeValue < 200000)
                {
                    homeInsuranceMultiplier = 0.0004583m; // 0.55% premium on the year for homes under 200k
                }
                else if (homeValue < 400000)
                {
                    homeInsuranceMultiplier = 0.000375m; // 0.45% premium on the year for homes between 200k and 400k
                }
                else if (homeValue < 700000)
                {
                    homeInsuranceMultiplier = 0.0003083m; // 0.37% premium on the year for homes between 400k and 700k
                }
                else
                {
                    homeInsuranceMultiplier = 0.0025m; // 0.3% premium on the year for homes over 700k
                }

                decimal homeInsurance = homeValue * homeInsuranceMultiplier;

                //car calculations
                decimal carValueloop = CalculateCarValue(carPayment, carLoanRate, carLoanLength, carLoanDP);

                if (carValueloop <= 15000)
                {
                    carInsuranceMultiplier = 0.00833m; // 10% premium on the year for cars under 15k
                }
                else if (carValueloop < 40000)
                {
                    carInsuranceMultiplier = 0.00625m; // 7.5% premium on the year for cars between 15k and 40k
                }
                else if (carValueloop <= 80000)
                {
                    carInsuranceMultiplier = 0.00542m; // 6.5% premium on the year for cars between 40k and 80k
                }
                else
                {
                    carInsuranceMultiplier = 0.00375m; // 4.5% premium on the year for cars over 80k
                }

                decimal carInsurance = carValueloop * carInsuranceMultiplier;
                decimal salesTaxMonthly = (carValueloop * CarSalesTax) / carLoanLength;

                //checks to make sure all money is allocated
                decimal totalOutflow = mortgage + homeInsurance + propertyTaxMonthly + carPayment + carInsurance + salesTaxMonthly + LeftoverMoney + Investments;

                //Compare total Needs spending to available Needs budget
                diff = (AnnualNetIncome / 12m) - totalOutflow;

                decimal adjustment = diff * 0.000001m;
                mortgagePct += adjustment;

                loopCount++;

            } 
            while (Math.Abs(diff) > 1m && loopCount <= 10000);

            // calculate final values for class lvl variables with newly calculated values from dowhile loop
            Mortgage = Needs * mortgagePct;
            CarPayment = Needs * 0.25m;
            HomeValue = CalculateHomeValue(Mortgage, homeLoanRate, homeLoanLength, homeLoanDP);
            PropertyTaxMonthly = HomeValue * PropertyTax / 12m;
            HomeInsurance = HomeValue * homeInsuranceMultiplier;
            CarValue = CalculateCarValue(CarPayment, carLoanRate, carLoanLength, carLoanDP);
            CarInsurance = CarValue * carInsuranceMultiplier;
            SalesTaxMontly = (CarValue * CarSalesTax) / carLoanLength;

            // ensure proper allocation of funds
            if (diff > 1m || diff < -1m) //pop up if the diff is off by more than a dollar
            {
                MessageBox.Show("diff has more than a dollar MOE. Needs solution.");
                return;
            }

            //retirement calculations
            endingRetireAcc = CalculateRetirementValue(currRetireAcc, Investments, tenPInMonths, (int)ytrInMonths, yearsTilRetirement, retireEndAge, currAge);
            // Update UI
            LblMortgage.Text = $"{Mortgage:C} Per Month";
            LblInsurance.Text = $"{HomeInsurance:C} Per Month";
            LblUtilities.Text = "$462.00 Per Month";
            LblCarPayment.Text = $"{CarPayment:C} Per Month";
            LblCarIns.Text = $"{CarInsurance:C} Per Month";
            LblInvestments.Text = $"{Investments:C} Per Month";
            LblLeftover.Text = $"{LeftoverMoney:C} Per Month";
            homeValuation.Text = $"The approximate property value you can afford is: {HomeValue:C}";
            carValuation.Text = $"The approximate car value you can afford is: {CarValue:C}";
            LblRetireAccExpectation.Text = $"the approximate retirement account balance will be: {endingRetireAcc:C}";
        }

        private void ClrBtn_Click(object sender, EventArgs e)
        {
            // Clear all and labels
            GrossIncTxtBox.Text = null;
            needsBudTxt.Text = null;
            wantsBudTxt.Text = null;
            savingsBudTxt.Text = null;
            LblMortgage.Text = null;
            LblCarIns.Text = null;
            LblCarPayment.Text = null;
            LblInsurance.Text = null;
            LblInvestments.Text = null;
            LblLeftover.Text = null;
            LblUtilities.Text = null;
            homeValuation.Text = null;
            carValuation.Text = null;
            FedCbox.SelectedItem = null;
            StateCbox.SelectedItem = null;
            paydayFrequency.SelectedItem = null;
            mortgageMonths.Text = "Months";
            mortgageDP.Text = "Down Payment ($)";
            mortgageAPR.Text = "APR";
            carMonths.Text = "Months";
            carDP.Text = "Down Payment ($)";
            carAPR.Text = "APR";
            retireCurrAge.Text = "Current Age";
            retireAge.Text = "Retirement Age";
            retireCurrentAcc.Text = "Current Savings";
            paydayFrequency.Text = "Frequency";
            needsBudTxt.Text = "needs budget (%)";
            wantsBudTxt.Text = "wants budget (%)";
            savingsBudTxt.Text = "savings budget (%)";
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //home value method
        private static decimal CalculateHomeValue(decimal mortgage, decimal homeLoanRate, decimal homeLoanLength, decimal homeLoanDP)
        {
            decimal numerator = mortgage;
            decimal denominator = (decimal)(((double)homeLoanRate * Math.Pow((1d + (double)homeLoanRate), (double)homeLoanLength)) /
                                         (Math.Pow((1d + (double)homeLoanRate), (double)homeLoanLength) - 1d));
            decimal homeBaseValue = (numerator / denominator);
            return (decimal)(homeBaseValue + homeLoanDP);
        }

        //car value method
        private static decimal CalculateCarValue(decimal CarPayment, decimal carLoanRate, decimal carLoanLength, decimal carLoanDP)
        {
            decimal numerator = CarPayment;
            decimal denominator = (decimal)(((double)carLoanRate * Math.Pow((1d + (double)carLoanRate), (double)carLoanLength)) / (Math.Pow((1d + (double)carLoanRate), (double)carLoanLength) - 1d));

            decimal carBaseValue = (numerator / denominator);
            return (decimal)(carBaseValue + carLoanDP);
        }

        //retirement value method
        private static decimal CalculateRetirementValue(decimal currRetireAcc, decimal Investments, decimal tenPInMonths, int ytrInMonths, int yearsTilRetirement, int retireEndAge, int currAge)
        {
            yearsTilRetirement = retireEndAge - currAge;
            ytrInMonths = yearsTilRetirement * 12;
            decimal endingRetireAcc = (decimal)((double)currRetireAcc * Math.Pow(1d + (double)tenPInMonths, (double)ytrInMonths) + (double)Investments * ((Math.Pow(1d + (double)tenPInMonths, (double)ytrInMonths) - 1d) / (double)tenPInMonths));
            return endingRetireAcc;
        }
    }
}

/* Improvements I would like to get around to
 * 
 * Currently, car insurance is built for one person. the car value that is spit out is meant to be divided by two if you choose the married option because that has no
 *            fiscal impact on car affordability. But it does impact insurance. ex: car value shows 60k, for a single person that will return a insurance price of 450 a month.
 *            But, for a married couple, that is 30k car per person, which returns a insurance price of 174.9 a month. which is 349.80 a month. 
 *            
 * Currently, I want users to apply trade in money to the down payment, but I would like to add a trade in value box that would increase the down payment.
 * 
 * Make multiple forms for a better user experience. Ex: Page 1, enter file status, state, income, frequency, budgeting percentages. 
 * Page 2 , enter home, car, and retirement calculations. 
 * Page 3, show results with a button to increase/decrease homepct or carpct if you want a more even split between home and car.
 */