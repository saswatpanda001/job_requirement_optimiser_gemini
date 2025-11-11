import { useState } from 'react';
import { FileText, Edit3 } from 'lucide-react';
import Header from '../component/Layout/header';
import Analyze from '../component/JobDescription/Analyze';  // ← Check this path
import Builder from '../component/JobDescription/Builder';

const Dashboard = () => {
  const [activeTab, setActiveTab] = useState('analyze');
  const [generatedJD, setGeneratedJD] = useState('');

  const handleGenerate = (jobDescription) => {
    setGeneratedJD(jobDescription);
    setActiveTab('analyze');
  };

  return (
    <div className="min-h-screen bg-gray-50">
      <Header />
      
      <div className="container mx-auto px-4 py-8 max-w-7xl">
        <div className="bg-white rounded-lg shadow-lg mb-8">
          <div className="flex border-b">
            <button
              onClick={() => setActiveTab('analyze')}
              className={`flex-1 px-6 py-4 font-semibold transition-colors flex items-center justify-center gap-2 ${
                activeTab === 'analyze'
                  ? 'bg-indigo-600 text-white'
                  : 'bg-gray-100 text-gray-600 hover:bg-gray-200'
              }`}
            >
              <FileText className="w-5 h-5" />
              Optimize Existing JD
            </button>
            <button
              onClick={() => setActiveTab('build')}
              className={`flex-1 px-6 py-4 font-semibold transition-colors flex items-center justify-center gap-2 ${
                activeTab === 'build'
                  ? 'bg-indigo-600 text-white'
                  : 'bg-gray-100 text-gray-600 hover:bg-gray-200'
              }`}
            >
              <Edit3 className="w-5 h-5" />
              Smart Builder
            </button>
          </div>

          <div className="p-8">
            {activeTab === 'analyze' ? (
              <Analyze initialJD={generatedJD} />
            ) : (
              <Builder onGenerate={handleGenerate} />
            )}
          </div>
        </div>
      </div>
    </div>
  );
};

export default Dashboard;