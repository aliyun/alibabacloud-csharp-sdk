// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListSmartVoiceGroupsResponseBody : TeaModel {
        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>627B30EB-1D0A-5C6D-8467-431626E0FA10</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The result set of voice groups.</para>
        /// </summary>
        [NameInMap("VoiceGroups")]
        [Validation(Required=false)]
        public List<ListSmartVoiceGroupsResponseBodyVoiceGroups> VoiceGroups { get; set; }
        public class ListSmartVoiceGroupsResponseBodyVoiceGroups : TeaModel {
            /// <summary>
            /// <para>The name of the voice group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Ultra HD</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The list of voices.</para>
            /// </summary>
            [NameInMap("VoiceList")]
            [Validation(Required=false)]
            public List<ListSmartVoiceGroupsResponseBodyVoiceGroupsVoiceList> VoiceList { get; set; }
            public class ListSmartVoiceGroupsResponseBodyVoiceGroupsVoiceList : TeaModel {
                /// <summary>
                /// <para>The description of the voice.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Female Voice</para>
                /// </summary>
                [NameInMap("Desc")]
                [Validation(Required=false)]
                public string Desc { get; set; }

                /// <summary>
                /// <para>The name of the voice.</para>
                /// 
                /// <b>Example:</b>
                /// <para>zhitian</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The remarks for the voice.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Chinese and English mixed</para>
                /// </summary>
                [NameInMap("Remark")]
                [Validation(Required=false)]
                public string Remark { get; set; }

                /// <summary>
                /// <para>The sample rates supported by the current voice.</para>
                /// 
                /// <b>Example:</b>
                /// <para>48000</para>
                /// </summary>
                [NameInMap("SupportSampleRate")]
                [Validation(Required=false)]
                public string SupportSampleRate { get; set; }

                /// <summary>
                /// <para>The voice type tag.</para>
                /// 
                /// <b>Example:</b>
                /// <para>General</para>
                /// </summary>
                [NameInMap("Tag")]
                [Validation(Required=false)]
                public string Tag { get; set; }

                /// <summary>
                /// <para>The ID of the voice.</para>
                /// 
                /// <b>Example:</b>
                /// <para>zhitian</para>
                /// </summary>
                [NameInMap("Voice")]
                [Validation(Required=false)]
                public string Voice { get; set; }

                /// <summary>
                /// <para>The speech service source of the voice.</para>
                /// 
                /// <b>Example:</b>
                /// <para>CosyVoice</para>
                /// </summary>
                [NameInMap("VoiceSource")]
                [Validation(Required=false)]
                public string VoiceSource { get; set; }

                /// <summary>
                /// <para>The voice type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Female</para>
                /// </summary>
                [NameInMap("VoiceType")]
                [Validation(Required=false)]
                public string VoiceType { get; set; }

                /// <summary>
                /// <para>The URL of the sample audio for the voice.</para>
                /// 
                /// <b>Example:</b>
                /// <para>https://***.com/zhitian.mp3</para>
                /// </summary>
                [NameInMap("VoiceUrl")]
                [Validation(Required=false)]
                public string VoiceUrl { get; set; }

            }

        }

    }

}
