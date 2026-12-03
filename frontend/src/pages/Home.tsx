function Home() {
	async function testBackend() {
		try {
			const response = await fetch('http://localhost:5038/api/health');
			const data = await response.json();
			console.log(data);
		} catch (error) {
			console.error('Error testing backend:', error);
		}
	}
	return (
		<div className="home">
			<h1>Welcome to the File Converter</h1>
			<p>
				This is a web application that allows you to edit images, convert files, and work with PDFs.
			</p>
			<p>
				Use the navigation bar above to access the different tools available in this application.
			</p>
			<button onClick={testBackend}>Test Backend</button>
		</div>
	)
}

export default Home