using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSUniversalLib
{
    public class Calculation
    {
        public static int GetQuantityForOrder(
            int categoryId,
            int supplierId,
            int count,
            float price,
            float discount)
        {
            if (count <= 0 || price <= 0 ||
                float.IsNaN(price) || float.IsInfinity(price))
            {
                return -1;
            }

            if (float.IsNaN(discount) ||
                float.IsInfinity(discount) ||
                discount < 0 || discount >= 100)
            {
                return -1;
            }

            double categoryCoefficient;

            switch (categoryId)
            {
                case 1:
                    categoryCoefficient = 2.3;
                    break;

                case 2:
                    categoryCoefficient = 4.5;
                    break;

                default:
                    return -1;
            }

            double lossRate;

            switch (supplierId)
            {
                case 1:
                    lossRate = 0.001;
                    break;

                case 2:
                    lossRate = 0.005;
                    break;

                default:
                    return -1;
            }

            double discountedPrice =
                price * (1.0 - discount / 100.0);

            double baseQuantity =
                count * discountedPrice * categoryCoefficient;

            double result =
                baseQuantity / (1.0 - lossRate);

            if (double.IsNaN(result) ||
                double.IsInfinity(result) ||
                result > int.MaxValue)
            {
                return -1;
            }

            return (int)Math.Ceiling(result);
        }
    }
}
