// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class DetectAudioForCustomizedVoiceJobResponseBody : TeaModel {
        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DetectAudioForCustomizedVoiceJobResponseBodyData Data { get; set; }
        public class DetectAudioForCustomizedVoiceJobResponseBodyData : TeaModel {
            /// <summary>
            /// <para>Indicates whether the audio passed the check. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: The audio passed the check.</description></item>
            /// <item><description>false: The audio failed the check.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Pass")]
            [Validation(Required=false)]
            public bool? Pass { get; set; }

            /// <summary>
            /// <para>The specific reason why the audio failed the check.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Pronunciation error, please read the contents of the copy accurately</para>
            /// </summary>
            [NameInMap("Reason")]
            [Validation(Required=false)]
            public string Reason { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b><b>11-DB8D-4A9A-875B-275798</b></b></b></para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the operation was successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The operation was successful.</description></item>
        /// <item><description>false: The operation failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
