// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetJobSummaryByPreComputeResponseBody : TeaModel {
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetJobSummaryByPreComputeResponseBodyData Data { get; set; }
        public class GetJobSummaryByPreComputeResponseBodyData : TeaModel {
            [NameInMap("jobSummaryInfoList")]
            [Validation(Required=false)]
            public List<GetJobSummaryByPreComputeResponseBodyDataJobSummaryInfoList> JobSummaryInfoList { get; set; }
            public class GetJobSummaryByPreComputeResponseBodyDataJobSummaryInfoList : TeaModel {
                [NameInMap("endNum")]
                [Validation(Required=false)]
                public int? EndNum { get; set; }

                [NameInMap("runNum")]
                [Validation(Required=false)]
                public int? RunNum { get; set; }

                [NameInMap("submittedNum")]
                [Validation(Required=false)]
                public int? SubmittedNum { get; set; }

                [NameInMap("time")]
                [Validation(Required=false)]
                public long? Time { get; set; }

                [NameInMap("total")]
                [Validation(Required=false)]
                public int? Total { get; set; }

            }

        }

        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
