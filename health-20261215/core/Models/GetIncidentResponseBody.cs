// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Health20261215.Models
{
    public class GetIncidentResponseBody : TeaModel {
        [NameInMap("Code")]
        [Validation(Required=false)]
        public int? Code { get; set; }

        /// <summary>
        /// <para>事件基础信息</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetIncidentResponseBodyData Data { get; set; }
        public class GetIncidentResponseBodyData : TeaModel {
            [NameInMap("EndTimeStamp")]
            [Validation(Required=false)]
            public long? EndTimeStamp { get; set; }

            [NameInMap("LastUpdateTimeStamp")]
            [Validation(Required=false)]
            public long? LastUpdateTimeStamp { get; set; }

            /// <summary>
            /// <para>事件类型，service_failure为服务异常</para>
            /// </summary>
            [NameInMap("PhdType")]
            [Validation(Required=false)]
            public string PhdType { get; set; }

            [NameInMap("StartTimeStamp")]
            [Validation(Required=false)]
            public long? StartTimeStamp { get; set; }

            /// <summary>
            /// <para>状态，1处理中，2已完成</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

            [NameInMap("Title")]
            [Validation(Required=false)]
            public GetIncidentResponseBodyDataTitle Title { get; set; }
            public class GetIncidentResponseBodyDataTitle : TeaModel {
                [NameInMap("En")]
                [Validation(Required=false)]
                public string En { get; set; }

                [NameInMap("Zh")]
                [Validation(Required=false)]
                public string Zh { get; set; }

            }

            /// <summary>
            /// <para>事件单号</para>
            /// </summary>
            [NameInMap("Vid")]
            [Validation(Required=false)]
            public string Vid { get; set; }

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
