// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class DescribeMeterImsMediaConvertUHDUsageResponseBody : TeaModel {
        /// <summary>
        /// <para>The metering data for MPS UHD transcoding in IMS.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<DescribeMeterImsMediaConvertUHDUsageResponseBodyData> Data { get; set; }
        public class DescribeMeterImsMediaConvertUHDUsageResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The duration. Unit: minutes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>308028</para>
            /// </summary>
            [NameInMap("Duration")]
            [Validation(Required=false)]
            public long? Duration { get; set; }

            /// <summary>
            /// <para>The transcoding specification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SuperResolution.Standard.1080P</para>
            /// </summary>
            [NameInMap("Specification")]
            [Validation(Required=false)]
            public string Specification { get; set; }

            /// <summary>
            /// <para>The start timestamp of the time period, which is a 10-digit UNIX timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1656950400</para>
            /// </summary>
            [NameInMap("Time")]
            [Validation(Required=false)]
            public long? Time { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BEA98A0C-7870-15FE-B96F-8880BB600A2C</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
