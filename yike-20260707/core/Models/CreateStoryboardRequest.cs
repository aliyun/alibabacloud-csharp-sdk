// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class CreateStoryboardRequest : TeaModel {
        /// <summary>
        /// <para>The aspect ratio. Valid values: 16:9, 9:16, 4:3, and 3:4. Other values are rejected. Default value: 9:16.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9:16</para>
        /// </summary>
        [NameInMap("AspectRatio")]
        [Validation(Required=false)]
        public string AspectRatio { get; set; }

        /// <summary>
        /// <para>The optional configuration parameters used when running a custom action.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;paramKey&quot;:&quot;bizDate&quot;,&quot;paramType&quot;:&quot;STRING&quot;,&quot;paramValue&quot;:&quot;20260418&quot;}]</para>
        /// </summary>
        [NameInMap("CustomParams")]
        [Validation(Required=false)]
        public string CustomParams { get; set; }

        /// <summary>
        /// <para>The language. Default value: zh.
        /// Supported languages: ar, de, en, es, fr, hi, id, ja, ko, ms, pt, ru, th, vi, yue, zh, and zh-tw.</para>
        /// <list type="bullet">
        /// <item><description>ar: Arabic</description></item>
        /// <item><description>de: German</description></item>
        /// <item><description>en: English</description></item>
        /// <item><description>es: Spanish</description></item>
        /// <item><description>fr: French</description></item>
        /// <item><description>hi: Hindi</description></item>
        /// <item><description>id: Indonesian</description></item>
        /// <item><description>ja: Japanese</description></item>
        /// <item><description>ko: Korean</description></item>
        /// <item><description>ms: Malay</description></item>
        /// <item><description>pt: Portuguese</description></item>
        /// <item><description>ru: Russian</description></item>
        /// <item><description>th: Thai</description></item>
        /// <item><description>vi: Vietnamese</description></item>
        /// <item><description>yue: Cantonese</description></item>
        /// <item><description>zh: Chinese</description></item>
        /// <item><description>zh-tw: Traditional Chinese</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Language")]
        [Validation(Required=false)]
        public string Language { get; set; }

        /// <summary>
        /// <para>The name of the storyboard. The name can be up to 64 characters in length. This parameter is optional and used only for display purposes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The resolution. Valid values: 720P and 1080P. Default value: 1080P.</para>
        /// 
        /// <b>Example:</b>
        /// <para>720P</para>
        /// </summary>
        [NameInMap("Resolution")]
        [Validation(Required=false)]
        public string Resolution { get; set; }

        /// <summary>
        /// <para>The scenario type. This is a scenario semantic declaration at the same level as StoryboardType, which determines the engine type used for delivering shot natural language semantics. This parameter is required when StoryboardType is set to marketing. Valid values: briefing-voiceover (news voiceover broadcasting) and creator-sales-oneshot (influencer sales one-shot). For other StoryboardType values, the default value is the StoryboardType itself. If explicitly specified, the value must match the StoryboardType. Otherwise, the request is rejected.</para>
        /// 
        /// <b>Example:</b>
        /// <para>briefing-voiceover</para>
        /// </summary>
        [NameInMap("ScriptType")]
        [Validation(Required=false)]
        public string ScriptType { get; set; }

        /// <summary>
        /// <para>The URL used to download the script content.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://aiacs.comm/verify">http://aiacs.comm/verify</a>***</para>
        /// </summary>
        [NameInMap("ScriptUrl")]
        [Validation(Required=false)]
        public string ScriptUrl { get; set; }

        /// <summary>
        /// <para>The storyboard type. Valid values: marketing (marketing scenarios), shortDrama (short drama scenarios), and general (general scenarios).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>marketing</para>
        /// </summary>
        [NameInMap("StoryboardType")]
        [Validation(Required=false)]
        public string StoryboardType { get; set; }

        /// <summary>
        /// <para>The description of the visual style. The description can be up to 512 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Minimalist tech style with bright colors</para>
        /// </summary>
        [NameInMap("Style")]
        [Validation(Required=false)]
        public string Style { get; set; }

        /// <summary>
        /// <para>The custom parameters. The value must be a JSON-formatted string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;test&quot;: &quot;test123&quot;}</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

        /// <summary>
        /// <para>The video model.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Wonder-Pro</para>
        /// </summary>
        [NameInMap("VideoModel")]
        [Validation(Required=false)]
        public string VideoModel { get; set; }

    }

}
