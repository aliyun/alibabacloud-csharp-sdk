// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth20190307.Models
{
    public class UpdateSceneConfigRequest : TeaModel {
        /// <summary>
        /// <para>The scenario configuration information in JSON format. For more information about the specific structure, see the configuration documentation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;faceCompareMode&quot;:&quot;AUTHORITY&quot;,&quot;certConfigs&quot;:[{&quot;index&quot;:0,&quot;model&quot;:&quot;ENROLL&quot;}],&quot;screenEvidence&quot;:false}</para>
        /// </summary>
        [NameInMap("config")]
        [Validation(Required=false)]
        public string Config { get; set; }

        /// <summary>
        /// <para>The ID of the willingness configuration.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>607</para>
        /// </summary>
        [NameInMap("id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The selected authentication scenario.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000012918</para>
        /// </summary>
        [NameInMap("sceneId")]
        [Validation(Required=false)]
        public long? SceneId { get; set; }

    }

}
