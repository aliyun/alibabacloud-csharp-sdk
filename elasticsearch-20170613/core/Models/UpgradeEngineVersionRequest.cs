// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Elasticsearch20170613.Models
{
    public class UpgradeEngineVersionRequest : TeaModel {
        /// <summary>
        /// <para>The list of plug-in configurations to be installed or uninstalled during the version upgrade.</para>
        /// </summary>
        [NameInMap("plugins")]
        [Validation(Required=false)]
        public List<UpgradeEngineVersionRequestPlugins> Plugins { get; set; }
        public class UpgradeEngineVersionRequestPlugins : TeaModel {
            /// <summary>
            /// <para>Specifies whether to install the plug-in. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: installs the plug-in.</description></item>
            /// <item><description>false: uninstalls the plug-in.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("enable")]
            [Validation(Required=false)]
            public string Enable { get; set; }

            /// <summary>
            /// <para>The file version of the plug-in. For more information, see the response of ListUserPlugin.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CAEQaRiBgIDI2tie6hkiIGIwM2I3MjZmNjk3YzR***</para>
            /// </summary>
            [NameInMap("fileVersion")]
            [Validation(Required=false)]
            public string FileVersion { get; set; }

            /// <summary>
            /// <para>The name of the plug-in.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dynamic-name</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The Elasticsearch version corresponding to the plug-in, such as 7.16.2.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7.16.2</para>
            /// </summary>
            [NameInMap("version")]
            [Validation(Required=false)]
            public string Version { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to skip the snapshot backup check. This parameter takes effect only for the current upgrade.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("skipSnapshotCheck")]
        [Validation(Required=false)]
        public bool? SkipSnapshotCheck { get; set; }

        /// <summary>
        /// <para>The upgrade type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>engineVersion: major engine version upgrade. This is the default value.</description></item>
        /// <item><description>aliVersion: kernel version upgrade.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>engineVersion</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The version after the upgrade. If type is set to engineVersion, the value is the instance version, such as 6.7. If type is set to aliVersion, the value is the kernel version, such as ali1.2.0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6.7</para>
        /// </summary>
        [NameInMap("version")]
        [Validation(Required=false)]
        public string Version { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the value, but you must ensure that it is unique among different requests. The token can contain only ASCII characters and cannot exceed 64 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5A2CFF0E-5718-45B5-9D4D-70B3FF****</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a pre-upgrade check. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: performs a check.</description></item>
        /// <item><description>false: does not perform a check. This is the default value.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Warning:  A version upgrade check involves the cluster YML file, plug-in configurations, cluster status, indexes, and resources. Perform a pre-upgrade check before the upgrade to avoid upgrade issues.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("dryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The update strategy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>blue_green: blue-green deployment.</description></item>
        /// <item><description>normal: in-place update.</description></item>
        /// <item><description>intelligent: intelligent update.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>blue_green</para>
        /// </summary>
        [NameInMap("updateStrategy")]
        [Validation(Required=false)]
        public string UpdateStrategy { get; set; }

    }

}
