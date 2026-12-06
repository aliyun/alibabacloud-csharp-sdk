// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetJobAnalyzeQuotaDistributionResponseBody : TeaModel {
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetJobAnalyzeQuotaDistributionResponseBodyData Data { get; set; }
        public class GetJobAnalyzeQuotaDistributionResponseBodyData : TeaModel {
            [NameInMap("currentTime")]
            [Validation(Required=false)]
            public long? CurrentTime { get; set; }

            [NameInMap("quotaNickname")]
            [Validation(Required=false)]
            public string QuotaNickname { get; set; }

            [NameInMap("running")]
            [Validation(Required=false)]
            public GetJobAnalyzeQuotaDistributionResponseBodyDataRunning Running { get; set; }
            public class GetJobAnalyzeQuotaDistributionResponseBodyDataRunning : TeaModel {
                [NameInMap("currentJob")]
                [Validation(Required=false)]
                public GetJobAnalyzeQuotaDistributionResponseBodyDataRunningCurrentJob CurrentJob { get; set; }
                public class GetJobAnalyzeQuotaDistributionResponseBodyDataRunningCurrentJob : TeaModel {
                    [NameInMap("cu")]
                    [Validation(Required=false)]
                    public int? Cu { get; set; }

                    [NameInMap("instanceId")]
                    [Validation(Required=false)]
                    public string InstanceId { get; set; }

                    [NameInMap("percent")]
                    [Validation(Required=false)]
                    public double? Percent { get; set; }

                    [NameInMap("priority")]
                    [Validation(Required=false)]
                    public int? Priority { get; set; }

                }

                [NameInMap("distribution")]
                [Validation(Required=false)]
                public List<GetJobAnalyzeQuotaDistributionResponseBodyDataRunningDistribution> Distribution { get; set; }
                public class GetJobAnalyzeQuotaDistributionResponseBodyDataRunningDistribution : TeaModel {
                    [NameInMap("cu")]
                    [Validation(Required=false)]
                    public int? Cu { get; set; }

                    [NameInMap("jobCount")]
                    [Validation(Required=false)]
                    public int? JobCount { get; set; }

                    [NameInMap("percent")]
                    [Validation(Required=false)]
                    public double? Percent { get; set; }

                    [NameInMap("priority")]
                    [Validation(Required=false)]
                    public int? Priority { get; set; }

                }

                [NameInMap("totalCu")]
                [Validation(Required=false)]
                public int? TotalCu { get; set; }

                [NameInMap("totalJobCount")]
                [Validation(Required=false)]
                public int? TotalJobCount { get; set; }

            }

            [NameInMap("waiting")]
            [Validation(Required=false)]
            public GetJobAnalyzeQuotaDistributionResponseBodyDataWaiting Waiting { get; set; }
            public class GetJobAnalyzeQuotaDistributionResponseBodyDataWaiting : TeaModel {
                [NameInMap("currentJob")]
                [Validation(Required=false)]
                public GetJobAnalyzeQuotaDistributionResponseBodyDataWaitingCurrentJob CurrentJob { get; set; }
                public class GetJobAnalyzeQuotaDistributionResponseBodyDataWaitingCurrentJob : TeaModel {
                    [NameInMap("cu")]
                    [Validation(Required=false)]
                    public int? Cu { get; set; }

                    [NameInMap("instanceId")]
                    [Validation(Required=false)]
                    public string InstanceId { get; set; }

                    [NameInMap("percent")]
                    [Validation(Required=false)]
                    public double? Percent { get; set; }

                    [NameInMap("priority")]
                    [Validation(Required=false)]
                    public int? Priority { get; set; }

                }

                [NameInMap("distribution")]
                [Validation(Required=false)]
                public List<GetJobAnalyzeQuotaDistributionResponseBodyDataWaitingDistribution> Distribution { get; set; }
                public class GetJobAnalyzeQuotaDistributionResponseBodyDataWaitingDistribution : TeaModel {
                    [NameInMap("cu")]
                    [Validation(Required=false)]
                    public int? Cu { get; set; }

                    [NameInMap("jobCount")]
                    [Validation(Required=false)]
                    public int? JobCount { get; set; }

                    [NameInMap("percent")]
                    [Validation(Required=false)]
                    public double? Percent { get; set; }

                    [NameInMap("priority")]
                    [Validation(Required=false)]
                    public int? Priority { get; set; }

                }

                [NameInMap("totalCu")]
                [Validation(Required=false)]
                public int? TotalCu { get; set; }

                [NameInMap("totalJobCount")]
                [Validation(Required=false)]
                public int? TotalJobCount { get; set; }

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
