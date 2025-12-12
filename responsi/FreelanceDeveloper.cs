namespace responsi
{
    public class FreelanceDeveloper : Developer
    {
        private const decimal RATE_HIGH = 500000;
        private const decimal RATE_MEDIUM = 400000;
        private const decimal RATE_LOW = 250000;

        public FreelanceDeveloper(string idDev, string namaDev, string namaProyek, string statusKontrak,
                                 int fiturSelesai, int jumlahBug, decimal budgetProyek)
            : base(idDev, namaDev, namaProyek, statusKontrak, fiturSelesai, jumlahBug, budgetProyek)
        {
        }

        public override double CalculateSkor()
        {
            if (FiturSelesai == 0)
            {
                return 0;
            }
            
            double skor = 100 * (1 - (2.0 * JumlahBug) / (3.0 * FiturSelesai));
            return Math.Max(0, skor);
        }

        public override decimal CalculateTotalGaji()
        {
            double skor = CalculateSkor();
            decimal ratePerFitur;

            if (skor >= 80)
            {
                ratePerFitur = RATE_HIGH;
            }
            else if (skor >= 50)
            {
                ratePerFitur = RATE_MEDIUM;
            }
            else
            {
                ratePerFitur = RATE_LOW;
            }

            decimal totalGaji = ratePerFitur * FiturSelesai;
            
            if (totalGaji > BudgetProyek)
            {
                return 0;
            }
            
            return totalGaji;
        }
    }
}
