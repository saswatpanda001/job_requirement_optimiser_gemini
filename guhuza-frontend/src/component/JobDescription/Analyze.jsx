import { useState, useEffect } from 'react';
import { Upload, FileText, Sparkles, Loader2 } from 'lucide-react';
import axios from '../../api/axios';
import AnalysisResults from './AnalysisResults';

const Analyze = ({ initialJD = '' }) => {
  const [jobDescription, setJobDescription] = useState(initialJD);
  const [uploadedFile, setUploadedFile] = useState(null);
  const [analysisResult, setAnalysisResult] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  useEffect(() => {
    if (initialJD) {
      setJobDescription(initialJD);
    }
  }, [initialJD]);

  const handleFileUpload = (event) => {
    const file = event.target.files[0];
    if (file) {
      setUploadedFile(file);
      const reader = new FileReader();
      reader.onload = (e) => {
        setJobDescription(e.target.result);
      };
      reader.readAsText(file);
    }
  };

  const analyzeJobDescription = async () => {
    if (!jobDescription.trim()) {
      setError('Please enter or upload a job description');
      return;
    }

    setLoading(true);
    setError('');

    try {
      const response = await axios.post('/jobdescription/analyze', {
        content: jobDescription
      });

      setAnalysisResult(response.data);
    } catch (err) {
      setError(err.response?.data?.error || 'Failed to analyze job description');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="space-y-8">
      <div>
        <h2 className="text-3xl font-bold text-gray-800 mb-2">Optimize Existing Job Description</h2>
        <p className="text-gray-600">Upload or paste your job description for AI-powered analysis</p>
      </div>

      {error && (
        <div className="p-4 bg-red-100 border border-red-300 text-red-700 rounded-lg">
          {error}
        </div>
      )}

      {/* <div className="bg-white rounded-lg shadow-md p-6">
        <label className="block text-sm font-medium text-gray-700 mb-2">
          Upload Job Description
        </label>
        <div className="border-2 border-dashed border-gray-300 rounded-lg p-8 text-center hover:border-indigo-400 transition-colors cursor-pointer">
          <input
            type="file"
            onChange={handleFileUpload}
            accept=".txt,.doc,.docx,.pdf"
            className="hidden"
            id="file-upload"
          />
          <label htmlFor="file-upload" className="cursor-pointer">
            <Upload className="w-12 h-12 mx-auto text-gray-400 mb-4" />
            <p className="text-gray-600 mb-2">
              {uploadedFile ? uploadedFile.name : 'Click to upload or drag and drop'}
            </p>
            <p className="text-sm text-gray-400">TXT, DOC, DOCX, PDF up to 10MB</p>
          </label>
        </div>
      </div> */}

      <div className="bg-white rounded-lg shadow-md p-6">
        <label className="block text-sm font-medium text-gray-700 mb-2">
           Paste Job Description
        </label>
        <textarea
          value={jobDescription}
          onChange={(e) => setJobDescription(e.target.value)}
          className="w-full h-64 p-4 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent resize-none"
          placeholder="Paste your job description here..."
        />
      </div>

      <button
        onClick={analyzeJobDescription}
        disabled={!jobDescription || loading}
        className="w-full px-4 py-2 bg-indigo-600 text-white rounded-lg hover:bg-indigo-700 disabled:bg-gray-300 disabled:cursor-not-allowed font-semibold flex items-center justify-center gap-2"
      >
        {loading ? (
          <>
            <Loader2 className="w-5 h-5 animate-spin" />
            Analyzing Job Description...
          </>
        ) : (
          <>
            <Sparkles className="w-5 h-5" />
            Analyze Job Description
          </>
        )}
      </button>

      {analysisResult && (
        <AnalysisResults 
          result={analysisResult} 
          jobDescription={jobDescription}
          setJobDescription={setJobDescription}
        />
      )}
    </div>
  );
};

export default Analyze;  // ← MAKE SURE THIS LINE EXISTS!