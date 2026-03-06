class cal{
	int add(int a, int b)
	{
		return a+b;
	}
	int add(double a, double b){
		return a+b;
	}
	public static void main(String[] args){
		cal ca=new cal();
		System.out.println("add integers 2:-" + ca.add(3,3));
		System.out.println("add integers 3:-" + ca.add(2,5,3));
		System.out.println("add integers:2-" + ca.add(3,5));

	}
}