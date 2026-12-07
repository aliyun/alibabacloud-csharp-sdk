// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class VodPackagingConfiguration : TeaModel {
        /// <summary>
        /// <para>The name of the packaging configuration. The name must be unique per user, can be up to 128 characters in length, and must be in the <c>[A-Za-z0-9_-]+</c> format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-config</para>
        /// </summary>
        [NameInMap("ConfigurationName")]
        [Validation(Required=false)]
        public string ConfigurationName { get; set; }

        /// <summary>
        /// <para>The time when the configuration was created. This value is returned by the service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2024-11-21T06:46:00Z</para>
        /// </summary>
        [NameInMap("CreateTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The description of the packaging configuration, which specifies the protocol, segment, or business purpose.</para>
        /// 
        /// <b>Example:</b>
        /// <para>HLS 6-second segment course video configuration</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the packaging group to which the configuration belongs. It can be up to 128 characters in length and must be in the <c>[A-Za-z0-9_-]+</c> format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-group</para>
        /// </summary>
        [NameInMap("GroupName")]
        [Validation(Required=false)]
        public string GroupName { get; set; }

        /// <summary>
        /// <para>The specific packaging parameters of the <c>VodPackagingConfig</c> type.</para>
        /// </summary>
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
