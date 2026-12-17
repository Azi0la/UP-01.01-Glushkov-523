using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP_01._01
{
    
    public partial class Products
    {
        List<ProductSizes> prodsiz = Core.Context.ProductSizes.ToList();
        public bool IsInStock
        {
            get
            {

                if (StockQuantity > 0) return true;
                else return false;

            }
        }

        public bool IsDiscountBig
        {
            get
            {

                if (Discount > 15) return true;
                else return false;

            }
        }

        public bool IsInSale
        {
            get
            {
                if (Discount > 0) return true;
                else return false;
            }
        }

        public float SalePrice
        {
            get
            {
                if (IsInSale == true)
                {
                    float newprice = (float)Price - ((float)Price / 100 * (float)Discount);
                    return newprice;
                }
                else
                {
                    return (float)Price;
                }
            }
        }

        public int Amount
        {
            get
            {
                int a = 0;
                foreach(ProductSizes prod in prodsiz)
                {
                    if (prod.ProductID == ID)
                    {
                        a = (int)(a + prod.Amount);
                    }
                }
                return a;
            }
        }

        /// <summary>
        /// Проверяет наличие фотографии у товара, чтобы ставить её, а не заглушку
        /// </summary>
        public string IsPicEnabled
        {
            get
            {
                string gg = Environment.CurrentDirectory.ToString();
                if (Photo == null || string.IsNullOrWhiteSpace(Photo))
                    return $"{gg}/Images/picture.png";

                else return ($"{gg}\\Images\\{Photo}");
            }
        }
    }
}
