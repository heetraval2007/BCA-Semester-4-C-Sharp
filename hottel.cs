using System;
class hottel{
	public static void Main(String[] args){
		String n;
		int price=0;
		int quantity;
		int total=0;
		int final=0;
		String[] itemlist=new String[100];
		int[] quantitylist=new int[100];
		int[] pricelist=new int[100];
		int[] totallist=new int[100];
		int index=0;

		do{
			Console.WriteLine("==============Hotel Menu=============");
			Console.WriteLine("1.	Coffee/Tea		049/-");
			Console.WriteLine("2.	Vadapav			025/-");
			Console.WriteLine("3.	pizza			149/-");
			Console.WriteLine("4.	Burger			070/-");
			Console.WriteLine("5.	Coldrink		020/-");

			Console.Write("\nEnter your order:-");
			int choice=Convert.ToInt32(Console.ReadLine());

			String item="";

			switch(choice){
				case 1:
					item="Coffee/Tea";
					Console.WriteLine("\n=>Coffee/Tea..");
					price=49;
					break;

				case 2:
					item="Vadapav";
					Console.WriteLine("\n=> Your Order is Vadapav..");
					price=25;
					break;

				case 3:
					item="Pizza";
					Console.WriteLine("\n=> Your Order is pizza..");
					price=149;
					break;

				case 4:
					item="Burger";
					Console.WriteLine("\n=> Your Order is Burger..");
					price=70;
					break;

				case 5:
					item="Coldrink";
					Console.WriteLine("\n=> Your Order is Coldrink..");
					price=20;
					break;

				default:	
					Console.WriteLine("\n=> Your Order is Invalid Choice!!");
					break;
			}

			if(item != ""){
				
				Console.Write("\nEnter your quantity:-");
				quantity = Convert.ToInt32(Console.ReadLine());

				total= quantity * price;
				final += total;

				Console.WriteLine("Your Total is:-"+ total);
				itemlist[index]= item;
				quantitylist[index]= quantity;
				pricelist[index]= price;
				totallist[index]= total;
				index++;
			}
			
			Console.Write("\nEnter 'y' for continue or Enter 'n':- ");
			n=Console.ReadLine();
		} while (n == "y");

		Console.WriteLine("=====================Final Bill==================");
		
		Console.WriteLine("{0,-20} {1,-10} {2,-10} {3,-10}", 
                  "Order Name", "Quantity", "Price", "Total");

for (int i = 0; i < index; i++)
{
    Console.WriteLine("{0,-20} {1,-10} {2,-10:F2} {3,-10:F2}",
                      itemlist[i],
                      quantitylist[i],
                      pricelist [i],   
                      totallist[i]);
}

		Console.WriteLine("\n\t\t      Your Grand Total is:-" + final);
		Console.WriteLine("==============Thank You Visit Again==============");

					

	}
}