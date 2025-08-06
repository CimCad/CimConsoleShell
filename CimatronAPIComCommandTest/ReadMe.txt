
Points to check before build and executing COM command.

1. In AssemblyInfo.cs com visibility must be true i.e. [assembly: ComVisible(true)] 
2.	Use platform 'x64'to build this project
2.	Output path of this project is must be the cimatron installation folder path
3.	After successfully building of this project, register your COM command to cimatron.
		a.	Open Cimatron Control Panel (in administration mode) -> Register API Command. 
			If this option not available then find this application in cimatron installation folder and open in administration mode.
		b. Select your dll path
		c. Select "MyPluginCommand" item in the list
		d. (optional) Select Icon
		e. Press 'Register API Command'

