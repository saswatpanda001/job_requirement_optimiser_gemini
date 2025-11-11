import { useState } from 'react';
import { CheckCircle, XCircle, AlertCircle, Plus } from 'lucide-react';

const SuggestionCard = ({ issue, jobDescription, setJobDescription }) => {
  const [status, setStatus] = useState(issue.accepted);

  const getSeverityIcon = (severity) => {
    switch(severity) {
      case 'critical': return <AlertCircle className="w-5 h-5 text-red-500" />;
      case 'recommended': return <AlertCircle className="w-5 h-5 text-yellow-500" />;
      case 'nice-to-have': return <CheckCircle className="w-5 h-5 text-blue-500" />;
      default: return <AlertCircle className="w-5 h-5 text-gray-500" />;
    }
  };

  const handleAccept = () => {
    if (issue.suggested) {
      let updatedJD = jobDescription;
      if (issue.original) {
        updatedJD = updatedJD.replace(issue.original, issue.suggested);
      } else {
        updatedJD += '\n\n' + issue.suggested;
      }
      console.log("data updated")
      setJobDescription(updatedJD);
    }
    setStatus(true);
  };

  const handleSkip = () => {
    setStatus(false);
  };

  return (
    <div className="bg-gray-50 p-4 rounded-lg">
      <div className="flex items-start gap-3 mb-3">
        {getSeverityIcon(issue.severity)}
        <div className="flex-1">
          <p className="font-medium text-gray-800 mb-1">{issue.text}</p>
          <p className="text-sm text-gray-600 mb-2">{issue.suggestion}</p>
          
          {issue.original && (
            <div className="mb-2">
              <p className="text-xs text-gray-500 mb-1">Original:</p>
              <p className="text-sm text-gray-700 bg-red-50 p-2 rounded line-through">{issue.original}</p>
            </div>
          )}
          
          {issue.suggested && (
            <div className="mb-3">
              <p className="text-xs text-gray-500 mb-1">Suggested:</p>
              <p className="text-sm text-gray-800 bg-green-50 p-2 rounded font-medium">{issue.suggested}</p>
            </div>
          )}
        </div>
      </div>

      {status === null ? (
        <div className="flex gap-2">
          <button
            onClick={handleAccept}
            className="flex-1 flex items-center justify-center gap-2 px-4 py-2 bg-green-600 text-white rounded-lg hover:bg-green-700 transition-colors text-sm"
          >
            <CheckCircle className="w-4 h-4" />
            Accept
          </button>
          <button
            onClick={handleSkip}
            className="flex-1 flex items-center justify-center gap-2 px-4 py-2 bg-gray-300 text-gray-700 rounded-lg hover:bg-gray-400 transition-colors text-sm"
          >
            <XCircle className="w-4 h-4" />
            Skip
          </button>
          <button
            className="px-4 py-2 bg-indigo-600 text-white rounded-lg hover:bg-indigo-700 transition-colors text-sm"
          >
            <Plus className="w-4 h-4" />
          </button>
        </div>
      ) : (
        <div className={`text-center py-2 rounded-lg font-medium text-sm ${
          status
            ? 'bg-green-100 text-green-800'
            : 'bg-gray-200 text-gray-600'
        }`}>
          {status ? '✓ Accepted' : '⊘ Skipped'}
        </div>
      )}
    </div>
  );
};

export default SuggestionCard;