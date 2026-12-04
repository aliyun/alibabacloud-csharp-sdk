// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.VoiceNavigator20180612.Models
{
    public class ModifyTTSConfigRequest : TeaModel {
        /// <summary>
        /// <para>The custom voice ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dc458bba-5a25-4cbc-b5c2</para>
        /// </summary>
        [NameInMap("AliCustomizedVoice")]
        [Validation(Required=false)]
        public string AliCustomizedVoice { get; set; }

        /// <summary>
        /// <para>The AppKey for the third-party voice configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5b358afc</para>
        /// </summary>
        [NameInMap("AppKey")]
        [Validation(Required=false)]
        public string AppKey { get; set; }

        /// <summary>
        /// <para>The background music name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>llgisdrn.wav</para>
        /// </summary>
        [NameInMap("BackgroundMusicName")]
        [Validation(Required=false)]
        public string BackgroundMusicName { get; set; }

        /// <summary>
        /// <para>The TTS engine.</para>
        /// 
        /// <b>Example:</b>
        /// <para>bailian</para>
        /// </summary>
        [NameInMap("Engine")]
        [Validation(Required=false)]
        public string Engine { get; set; }

        /// <summary>
        /// <para>The iFLYTEK engine parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Voice&quot;:&quot;aisjinger&quot;}</para>
        /// </summary>
        [NameInMap("EngineXunfei")]
        [Validation(Required=false)]
        public string EngineXunfei { get; set; }

        /// <summary>
        /// <para>The TTS extended parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;thirdVoiceConfigUuid&quot;:&quot;4805535c5dda69d482a6134a831dbc38&quot;}</para>
        /// </summary>
        [NameInMap("ExtParams")]
        [Validation(Required=false)]
        public string ExtParams { get; set; }

        /// <summary>
        /// <para>The scenario ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8a9bdaa895a748528a15b50c281e6474</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The type used to invoke the TTS service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Managed</para>
        /// </summary>
        [NameInMap("NlsServiceType")]
        [Validation(Required=false)]
        public string NlsServiceType { get; set; }

        /// <summary>
        /// <para>The pitch rate.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("PitchRate")]
        [Validation(Required=false)]
        public string PitchRate { get; set; }

        /// <summary>
        /// <para>The speech rate.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("SpeechRate")]
        [Validation(Required=false)]
        public string SpeechRate { get; set; }

        /// <summary>
        /// <para>The TTS correction dictionary.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;pronunciation&quot;:&quot;Huanqian&quot;,&quot;word&quot;:&quot;repay money&quot;}]</para>
        /// </summary>
        [NameInMap("TtsOverrides")]
        [Validation(Required=false)]
        public string TtsOverrides { get; set; }

        /// <summary>
        /// <para>The TTS correction dictionary ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>94001ae8-72fd-4f93-84dc-e58e2b20363b</para>
        /// </summary>
        [NameInMap("TtsOverridesUuid")]
        [Validation(Required=false)]
        public string TtsOverridesUuid { get; set; }

        /// <summary>
        /// <para>The voice.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aixia</para>
        /// </summary>
        [NameInMap("Voice")]
        [Validation(Required=false)]
        public string Voice { get; set; }

        /// <summary>
        /// <para>The volume.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("Volume")]
        [Validation(Required=false)]
        public string Volume { get; set; }

    }

}
