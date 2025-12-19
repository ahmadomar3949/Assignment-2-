Console.WriteLine("Entre price of product");
double PricePro=Convert.ToDouble(Console.ReadLine());
Console.WriteLine("numder of pieces purchased");
int NumPurchased=Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Type of customer (reguler  or vip)");
var CustomerType=Console.ReadLine();
while(CustomerType!= "reguler" && CustomerType != "vip")
{
    Console.WriteLine("invalid type Customer");
    Console.WriteLine("Type of customer (reguler  or vip)");
     CustomerType = Console.ReadLine();
   

}
if (CustomerType == ("vip")) {
    double FinalPrice = PricePro *0.20 ;
    double FinalPrice2 = PricePro - FinalPrice;
    double TotalPrice = FinalPrice * NumPurchased;
    Console.WriteLine($"The type of customer is :({CustomerType}) he take 20% Discount the Finale peice is :{FinalPrice2} and numer of product purchased is :{NumPurchased} total :{TotalPrice}");
}else if (CustomerType == ("reguler")&& NumPurchased >=5)
{
    double FinalPrice = PricePro * 0.10;
    double FinalPrice2 = PricePro - FinalPrice;
    double TotalPrice = FinalPrice * NumPurchased;

    Console.WriteLine($"The type of customer is :({CustomerType}) he take 10% Discount the Finale peice is :{FinalPrice2} and numer of product purchased is :{NumPurchased}total :{TotalPrice}");

}
else
{
    double TotalPrice = PricePro * NumPurchased;

    Console.WriteLine($"The type of customer is({CustomerType})  and numer of product purchased is{NumPurchased}  total :{TotalPrice}")  ;

}