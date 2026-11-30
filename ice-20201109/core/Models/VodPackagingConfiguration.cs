// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class VodPackagingConfiguration : TeaModel {
        /// <summary>
        /// <para>The name of the packaging configuration. The name can be up to 128 characters in length, must match the [A-Za-z0-9_-]+ format, and must be unique per user.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-config</para>
        /// </summary>
        [NameInMap("ConfigurationName")]
        [Validation(Required=false)]
        public string ConfigurationName { get; set; }

        /// <summary>
        /// <para>The creation time.</para>
        /// </summary>
        [NameInMap("CreateTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The description of the packaging configuration.</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the packaging group. The name can be up to 128 characters in length and must match the [A-Za-z0-9_-]+ format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-group</para>
        /// </summary>
        [NameInMap("GroupName")]
        [Validation(Required=false)]
        public string GroupName { get; set; }

        [NameInMap("PackageConfig")]
        [Validation(Required=false)]
        public VodPackagingConfig PackageConfig { get; set; }

        /// <summary>
        /// <para>The packaging type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>HLS: HLS protocol playback format.</description></item>
        /// <item><description>HLS_CMAF: CMAF playback format for the HLS protocol.</description></item>
        /// <item><description>DASH: DASH protocol playback format.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>HLS</para>
        /// </summary>
        [NameInMap("Protocol")]
        [Validation(Required=false)]
        public string Protocol { get; set; }

    }

}
