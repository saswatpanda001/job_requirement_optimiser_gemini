import { Link } from 'react-router-dom';
import { Sparkles, FileText, Edit3, BarChart3, Shield } from 'lucide-react';

const Home = () => {
  return (
    <div className="min-h-screen bg-gradient-to-br from-blue-50 to-indigo-100">
      {/* Hero Section */}
      <div className="container mx-auto px-4 py-16">
        <div className="text-center mb-16">
          <div className="flex items-center justify-center gap-3 mb-6">
            <Sparkles className="w-16 h-16 text-indigo-600" />
            <h1 className="text-5xl md:text-6xl font-bold text-gray-800">Guhuza</h1>
          </div>
          <p className="text-2xl text-gray-700 mb-4">AI-Powered Job Description Optimizer</p>
          <p className="text-lg text-gray-600 mb-8 max-w-2xl mx-auto">
            Create inclusive, bias-free, and highly optimized job descriptions that attract the best candidates
          </p>
          <div className="flex gap-4 justify-center">
            <Link to="/register" className="btn btn-primary text-lg px-8 py-3">
              Get Started Free
            </Link>
            <Link to="/login" className="btn btn-secondary text-lg px-8 py-3">
              Login
            </Link>
          </div>
        </div>

        {/* Features Section */}
        <div className="grid md:grid-cols-2 lg:grid-cols-4 gap-8 mb-16">
          <div className="card text-center">
            <FileText className="w-12 h-12 text-indigo-600 mx-auto mb-4" />
            <h3 className="text-xl font-bold mb-2">Analyze Existing JDs</h3>
            <p className="text-gray-600">Upload or paste your job descriptions for comprehensive AI analysis</p>
          </div>

          <div className="card text-center">
            <Edit3 className="w-12 h-12 text-indigo-600 mx-auto mb-4" />
            <h3 className="text-xl font-bold mb-2">Smart Builder</h3>
            <p className="text-gray-600">Generate professional JDs from minimal input using advanced AI</p>
          </div>

          <div className="card text-center">
            <BarChart3 className="w-12 h-12 text-indigo-600 mx-auto mb-4" />
            <h3 className="text-xl font-bold mb-2">Quality Scoring</h3>
            <p className="text-gray-600">Get detailed scores across 9 evaluation categories with actionable insights</p>
          </div>

          <div className="card text-center">
            <Shield className="w-12 h-12 text-indigo-600 mx-auto mb-4" />
            <h3 className="text-xl font-bold mb-2">Bias Detection</h3>
            <p className="text-gray-600">Identify and eliminate discriminatory language for inclusive hiring</p>
          </div>
        </div>

        {/* How It Works */}
        <div className="card max-w-4xl mx-auto">
          <h2 className="text-3xl font-bold text-gray-800 mb-8 text-center">How It Works</h2>
          <div className="space-y-6">
            <div className="flex gap-4">
              <div className="flex-shrink-0 w-10 h-10 bg-indigo-600 text-white rounded-full flex items-center justify-center font-bold">
                1
              </div>
              <div>
                <h4 className="font-bold text-lg mb-1">Upload or Create</h4>
                <p className="text-gray-600">Upload an existing job description or use our Smart Builder to create one from scratch</p>
              </div>
            </div>

            <div className="flex gap-4">
              <div className="flex-shrink-0 w-10 h-10 bg-indigo-600 text-white rounded-full flex items-center justify-center font-bold">
                2
              </div>
              <div>
                <h4 className="font-bold text-lg mb-1">AI Analysis</h4>
                <p className="text-gray-600">Our advanced AI evaluates your JD across 9 categories including bias detection, clarity, and completeness</p>
              </div>
            </div>

            <div className="flex gap-4">
              <div className="flex-shrink-0 w-10 h-10 bg-indigo-600 text-white rounded-full flex items-center justify-center font-bold">
                3
              </div>
              <div>
                <h4 className="font-bold text-lg mb-1">Review Suggestions</h4>
                <p className="text-gray-600">Accept, skip, or customize AI-powered suggestions to improve your job description</p>
              </div>
            </div>

            <div className="flex gap-4">
              <div className="flex-shrink-0 w-10 h-10 bg-indigo-600 text-white rounded-full flex items-center justify-center font-bold">
                4
              </div>
              <div>
                <h4 className="font-bold text-lg mb-1">Post & Match</h4>
                <p className="text-gray-600">Post your optimized JD on Guhuza and start matching with qualified candidates</p>
              </div>
            </div>
          </div>
        </div>

        {/* CTA Section */}
        <div className="text-center mt-16">
          <h2 className="text-3xl font-bold text-gray-800 mb-4">Ready to Optimize Your Job Descriptions?</h2>
          <p className="text-gray-600 mb-8">Join hundreds of companies creating better, more inclusive job postings</p>
          <Link to="/register" className="btn btn-primary text-lg px-8 py-3 inline-block">
            Start Free Trial
          </Link>
        </div>
      </div>

      {/* Footer */}
      <footer className="bg-white border-t border-gray-200 py-8">
        <div className="container mx-auto px-4 text-center text-gray-600">
          <p className="mb-2">© 2025 Guhuza Team | Capstone Project - Conestoga College</p>
          <div className="flex gap-4 justify-center">
            <a href="https://guhuza.com" target="_blank" rel="noopener noreferrer" className="text-indigo-600 hover:underline">
              Guhuza.com
            </a>
            <span>•</span>
            <a href="https://linktr.ee/guhuza" target="_blank" rel="noopener noreferrer" className="text-indigo-600 hover:underline">
              Social Links
            </a>
          </div>
        </div>
      </footer>
    </div>
  );
};

export default Home;