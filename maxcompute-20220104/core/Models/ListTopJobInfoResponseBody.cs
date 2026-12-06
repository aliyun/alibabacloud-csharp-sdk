// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListTopJobInfoResponseBody : TeaModel {
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListTopJobInfoResponseBodyData Data { get; set; }
        public class ListTopJobInfoResponseBodyData : TeaModel {
            [NameInMap("jobInfoType")]
            [Validation(Required=false)]
            public string JobInfoType { get; set; }

            [NameInMap("metric")]
            [Validation(Required=false)]
            public string Metric { get; set; }

            [NameInMap("topJobInfoList")]
            [Validation(Required=false)]
            public List<ListTopJobInfoResponseBodyDataTopJobInfoList> TopJobInfoList { get; set; }
            public class ListTopJobInfoResponseBodyDataTopJobInfoList : TeaModel {
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                [NameInMap("valueMap")]
                [Validation(Required=false)]
                public Dictionary<string, double?> ValueMap { get; set; }

            }

            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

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
