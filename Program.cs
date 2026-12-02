print("Lorem ipsum dolor sit amet, consectetur adipiscing elit. Proin blandit ipsum at leo aliquet, id ullamcorper velit ultricies. Donec tempor vitae magna non varius. Phasellus sit amet tortor quis dolor malesuada mattis. In eu condimentum justo, et dictum enim. Phasellus commodo arcu sed blandit hendrerit. Suspendisse potenti. Pellentesque ut lorem enim. Aliquam viverra bibendum justo, et faucibus ex sollicitudin in. Sed non commodo ligula, nec facilisis magna. Proin sed aliquam mauris, iaculis eleifend nisi. Quisque id ultrices nisl. Donec vel facilisis felis, eu bibendum justo. Praesent elementum, sem vel tincidunt ornare, ante augue vehicula purus, quis dictum nisi justo et magna. Morbi vel libero ultricies risus porttitor aliquet. ");

static void print(string s)
{
    int delay = 50;
    for (int i = 0; i < s.Length; i++)
    {
        Console.Write(s[i]);
        if (Console.KeyAvailable) { delay = 0; }
        Thread.Sleep(delay);
    }
    Console.Write("\n");
}