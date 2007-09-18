// MetaphysicsIndustries_Build_TestApp.cpp : main project file.

#include "stdafx.h"
#include "MetaphysicsIndustries_Build_TestAppForm.h"

using namespace MetaphysicsIndustries_Build_TestApp;

[STAThreadAttribute]
int main(array<System::String ^> ^args)
{
	// Enabling Windows XP visual effects before any controls are created
	Application::EnableVisualStyles();
	Application::SetCompatibleTextRenderingDefault(false); 

	// Create the main window and run it
	Form^	f;
	f = gcnew MetaphysicsIndustries_Build_TestAppForm;
	Application::Run(f);
	return 0;
}
