// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class CreateHotwordLibraryShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The description of the hotword library. The maximum length is 200 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A lexicon of celebrity names</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The list of hotwords. The maximum number of hotwords is 300.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Hotwords")]
        [Validation(Required=false)]
        public string HotwordsShrink { get; set; }

        /// <summary>
        /// <para>The name of the hotword library. The maximum length is 100 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my_hotwords</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The scenarios of the hotword library. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>ASR: ASR intelligent text recognition.</para>
        /// </description></item>
        /// <item><description><para>StructuredMediaAssets: structured media assets.</para>
        /// </description></item>
        /// <item><description><para>VideoTranslation: video translation.</para>
        /// </description></item>
        /// </list>
        /// <para>This field cannot be modified after the hotword library is created.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ASR</para>
        /// </summary>
        [NameInMap("UsageScenario")]
        [Validation(Required=false)]
        public string UsageScenario { get; set; }

    }

}
