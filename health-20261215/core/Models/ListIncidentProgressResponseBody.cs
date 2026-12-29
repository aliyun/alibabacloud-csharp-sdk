// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Health20261215.Models
{
    public class ListIncidentProgressResponseBody : TeaModel {
        [NameInMap("Code")]
        [Validation(Required=false)]
        public int? Code { get; set; }

        /// <summary>
        /// <para>处理进展列表</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListIncidentProgressResponseBodyData> Data { get; set; }
        public class ListIncidentProgressResponseBodyData : TeaModel {
            [NameInMap("GmtCreateTimeStamp")]
            [Validation(Required=false)]
            public long? GmtCreateTimeStamp { get; set; }

            /// <summary>
            /// <para>事件单号</para>
            /// </summary>
            [NameInMap("PhdVid")]
            [Validation(Required=false)]
            public string PhdVid { get; set; }

            [NameInMap("ProgressDesc")]
            [Validation(Required=false)]
            public ListIncidentProgressResponseBodyDataProgressDesc ProgressDesc { get; set; }
            public class ListIncidentProgressResponseBodyDataProgressDesc : TeaModel {
                [NameInMap("En")]
                [Validation(Required=false)]
                public string En { get; set; }

                [NameInMap("Zh")]
                [Validation(Required=false)]
                public string Zh { get; set; }

            }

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
