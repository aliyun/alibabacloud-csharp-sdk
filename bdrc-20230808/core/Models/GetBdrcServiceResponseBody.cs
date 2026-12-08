// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BDRC20230808.Models
{
    public class GetBdrcServiceResponseBody : TeaModel {
        /// <summary>
        /// <para>The data returned when the call is successful.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetBdrcServiceResponseBodyData Data { get; set; }
        public class GetBdrcServiceResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The time when the service was activated. This value is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1726169608</para>
            /// </summary>
            [NameInMap("OpenTime")]
            [Validation(Required=false)]
            public long? OpenTime { get; set; }

            /// <summary>
            /// <para>The time when the data protection score was last updated. This value is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1726169608</para>
            /// </summary>
            [NameInMap("ProtectionScoreUpdatedTime")]
            [Validation(Required=false)]
            public long? ProtectionScoreUpdatedTime { get; set; }

            /// <summary>
            /// <para>The service initialization status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("ServiceInitializeStatus")]
            [Validation(Required=false)]
            public string ServiceInitializeStatus { get; set; }

            /// <summary>
            /// <para>The service enabling status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OPENED</para>
            /// </summary>
            [NameInMap("ServiceStatus")]
            [Validation(Required=false)]
            public string ServiceStatus { get; set; }

        }

        /// <summary>
        /// <para>The unique ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5748C531-80B1-5C31-8421-63A1830B9E48</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
