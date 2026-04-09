class calculator{
	static void main(string[] args){
		int a = 15;
		int b = 7;
		
		console.WriteLine("hasil penambahan = {0} + {1} = {2}", a, b, penambahan(a, b));
		console.WriteLine("hasil pengurangan = {0} + {1} = {2}", a, b, pengurangan(a, b));
		
		console.WriteLine("\nPress key to exit");
		console.ReadKey();
	}
	
	static int penambahan(int a, int b) {
		return a + b;
	}
	
	static int pengurangan(int a, int b) {
		return a - b;
	}
}