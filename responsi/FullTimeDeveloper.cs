namespace responsi
{
    public class FullTimeDeveloper : Developer
    {
        private const decimal GAJI_POKOK = 5000000;
        private const int BONUS_PER_SKOR = 20000;

        public FullTimeDeveloper(string idDev, string namaDev, string namaProyek, string statusKontrak,
                                int fiturSelesai, int jumlahBug, decimal budgetProyek)
            : base(idDev, namaDev, namaProyek, statusKontrak, fiturSelesai, jumlahBug, budgetProyek)
        {
        }

        public override double CalculateSkor()
        {
            return 10 * FiturSelesai - 5 * JumlahBug;
        }

        public override decimal CalculateTotalGaji()
        {
            double skor = CalculateSkor();
            decimal totalGaji = GAJI_POKOK + (decimal)(skor * BONUS_PER_SKOR);
            
            if (totalGaji > BudgetProyek)
            {
                return 0;
            }
            
            return totalGaji;
        }
    }
}
