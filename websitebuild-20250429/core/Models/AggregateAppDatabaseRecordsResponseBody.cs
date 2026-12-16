// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class AggregateAppDatabaseRecordsResponseBody : TeaModel {
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        [NameInMap("Data")]
        [Validation(Required=false)]
        public AggregateAppDatabaseRecordsResponseBodyData Data { get; set; }
        public class AggregateAppDatabaseRecordsResponseBodyData : TeaModel {
            [NameInMap("Rows")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Rows { get; set; }

            [NameInMap("Specs")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Specs { get; set; }

            [NameInMap("Values")]
            [Validation(Required=false)]
            public List<object> Values { get; set; }

        }

        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
