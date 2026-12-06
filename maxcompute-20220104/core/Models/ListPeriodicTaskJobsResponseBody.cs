// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListPeriodicTaskJobsResponseBody : TeaModel {
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListPeriodicTaskJobsResponseBodyData Data { get; set; }
        public class ListPeriodicTaskJobsResponseBodyData : TeaModel {
            [NameInMap("dataList")]
            [Validation(Required=false)]
            public List<ListPeriodicTaskJobsResponseBodyDataDataList> DataList { get; set; }
            public class ListPeriodicTaskJobsResponseBodyDataDataList : TeaModel {
                [NameInMap("endAtTime")]
                [Validation(Required=false)]
                public long? EndAtTime { get; set; }

                [NameInMap("instId")]
                [Validation(Required=false)]
                public string InstId { get; set; }

                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                [NameInMap("submittedAtTime")]
                [Validation(Required=false)]
                public long? SubmittedAtTime { get; set; }

            }

            [NameInMap("marker")]
            [Validation(Required=false)]
            public string Marker { get; set; }

            [NameInMap("maxItem")]
            [Validation(Required=false)]
            public int? MaxItem { get; set; }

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
