// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListSimilarJobInfosResponseBody : TeaModel {
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListSimilarJobInfosResponseBodyData Data { get; set; }
        public class ListSimilarJobInfosResponseBodyData : TeaModel {
            [NameInMap("jobInfoList")]
            [Validation(Required=false)]
            public List<ListSimilarJobInfosResponseBodyDataJobInfoList> JobInfoList { get; set; }
            public class ListSimilarJobInfosResponseBodyDataJobInfoList : TeaModel {
                [NameInMap("cu")]
                [Validation(Required=false)]
                public double? Cu { get; set; }

                [NameInMap("cuUsage")]
                [Validation(Required=false)]
                public long? CuUsage { get; set; }

                [NameInMap("extNodeId")]
                [Validation(Required=false)]
                public string ExtNodeId { get; set; }

                [NameInMap("extNodeName")]
                [Validation(Required=false)]
                public string ExtNodeName { get; set; }

                [NameInMap("inputBytes")]
                [Validation(Required=false)]
                public double? InputBytes { get; set; }

                [NameInMap("instanceId")]
                [Validation(Required=false)]
                public string InstanceId { get; set; }

                [NameInMap("jobOwner")]
                [Validation(Required=false)]
                public string JobOwner { get; set; }

                [NameInMap("jobType")]
                [Validation(Required=false)]
                public string JobType { get; set; }

                [NameInMap("memoryUsage")]
                [Validation(Required=false)]
                public long? MemoryUsage { get; set; }

                [NameInMap("priority")]
                [Validation(Required=false)]
                public long? Priority { get; set; }

                [NameInMap("project")]
                [Validation(Required=false)]
                public string Project { get; set; }

                [NameInMap("quotaNickname")]
                [Validation(Required=false)]
                public string QuotaNickname { get; set; }

                [NameInMap("quotaType")]
                [Validation(Required=false)]
                public string QuotaType { get; set; }

                [NameInMap("runningTime")]
                [Validation(Required=false)]
                public long? RunningTime { get; set; }

                [NameInMap("signature")]
                [Validation(Required=false)]
                public string Signature { get; set; }

                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                [NameInMap("submittedAtTime")]
                [Validation(Required=false)]
                public long? SubmittedAtTime { get; set; }

                [NameInMap("taskName")]
                [Validation(Required=false)]
                public string TaskName { get; set; }

                [NameInMap("waitingTime")]
                [Validation(Required=false)]
                public long? WaitingTime { get; set; }

            }

            [NameInMap("pageNumber")]
            [Validation(Required=false)]
            public long? PageNumber { get; set; }

            [NameInMap("pageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            [NameInMap("totalCount")]
            [Validation(Required=false)]
            public long? TotalCount { get; set; }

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
