// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class AddDataSourceRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the client group used to access the data source.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cl-0004i0nlngorvgjpl7ck</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        /// <summary>
        /// <para>The connection information of the data source, which describes how to access the data source. Examples:</para>
        /// <list type="bullet">
        /// <item><description>On-premises NAS data source:
        /// {
        ///   &quot;dataServerAddresses&quot;: [
        ///   {
        ///       &quot;host&quot;: &quot;123.123.123.123&quot;,
        ///       &quot;port&quot;: &quot;8080&quot;
        ///   }
        ///   ],
        ///   &quot;sharePath&quot;: &quot;/share&quot;,
        ///   &quot;mountOptions&quot;: &quot;vers=3&quot;,
        ///   &quot;fileSystemType&quot;: &quot;nfs&quot;
        /// }</description></item>
        /// <item><description>CPFS for AI data source:
        /// {&quot;vpcMountTarget&quot;:&quot;cpfs-010wn***wy-vpc-ta***8.cn-shanghai.cpfs.aliyuncs.com&quot;,&quot;sharePath&quot;:&quot;/&quot;}</description></item>
        /// <item><description>Other large-scale file system data source:
        /// {&quot;path&quot;:&quot;/mnt&quot;}</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;dataServerAddresses&quot;: [
        ///         {
        ///             &quot;host&quot;: &quot;123.123.123.123&quot;,
        ///             &quot;port&quot;: &quot;8080&quot;
        ///         }
        ///     ],
        ///     &quot;sharePath&quot;: &quot;/share&quot;,
        ///     &quot;mountOptions&quot;: &quot;vers=3&quot;,
        ///     &quot;fileSystemType&quot;: &quot;nfs&quot;
        /// }</para>
        /// </summary>
        [NameInMap("ConnectionInfo")]
        [Validation(Required=false)]
        public string ConnectionInfo { get; set; }

        /// <summary>
        /// <para>The access credential for the data source. This parameter is required for on-premises NAS data sources that use the SMB protocol, OSS protocol-compatible data sources, and S3 protocol-compatible data sources. Examples:</para>
        /// <list type="bullet">
        /// <item><description>On-premises NAS data source (SMB protocol):
        /// {
        ///   &quot;mountUsername&quot;: &quot;*****&quot;,
        ///   &quot;mountPassword&quot;: &quot;*****&quot;
        /// }</description></item>
        /// <item><description>OSS protocol-compatible data source or S3 protocol-compatible data source:
        /// {
        ///   &quot;accessKeyId&quot;: &quot;*****&quot;,
        ///   &quot;accessKeySecret&quot;: &quot;*****&quot;
        /// }</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;mountUsername&quot;: &quot;<em><b><b>&quot;,
        ///     &quot;mountPassword&quot;: &quot;</b></b></em>&quot;
        /// }</para>
        /// </summary>
        [NameInMap("Credential")]
        [Validation(Required=false)]
        public string Credential { get; set; }

        /// <summary>
        /// <para>The name of the data source.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MyLocalNas</para>
        /// </summary>
        [NameInMap("DataSourceName")]
        [Validation(Required=false)]
        public string DataSourceName { get; set; }

        /// <summary>
        /// <para>The type of the data source.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>COMMON_NAS</para>
        /// </summary>
        [NameInMap("DataSourceType")]
        [Validation(Required=false)]
        public string DataSourceType { get; set; }

        /// <summary>
        /// <para>The filter that specifies the files to be excluded. This parameter is used only for data source analysis in the archiving feature. Do not use this parameter in other scenarios.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;/home/alice/log&quot;]</para>
        /// </summary>
        [NameInMap("Exclude")]
        [Validation(Required=false)]
        public string Exclude { get; set; }

        /// <summary>
        /// <para>The filter that specifies the files to be included. This parameter is used only for data source analysis in the archiving feature. Do not use this parameter in other scenarios.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;/home/alice&quot;, &quot;/home/bob&quot;]</para>
        /// </summary>
        [NameInMap("Include")]
        [Validation(Required=false)]
        public string Include { get; set; }

        /// <summary>
        /// <para>The index level. This parameter is used only for data source analysis in the archiving feature. Do not use this parameter in other scenarios. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>OFF: No index is created.</description></item>
        /// <item><description>META: metadata index</description></item>
        /// <item><description>ALL: full-text index (deprecated)</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>META</para>
        /// </summary>
        [NameInMap("IndexLevel")]
        [Validation(Required=false)]
        public string IndexLevel { get; set; }

        /// <summary>
        /// <para>The data source analysis options. This parameter is used only for data source analysis in the archiving feature. Do not use this parameter in other scenarios.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("Options")]
        [Validation(Required=false)]
        public string Options { get; set; }

        /// <summary>
        /// <para>The list of paths for data source analysis. This parameter is used only for data source analysis in the archiving feature. Do not use this parameter in other scenarios.</para>
        /// </summary>
        [NameInMap("Path")]
        [Validation(Required=false)]
        public List<string> Path { get; set; }

        /// <summary>
        /// <para>The execution cycle. This parameter is used only for data source analysis in the archiving feature. Do not use this parameter in other scenarios. Format: I{startTime}{interval}. This indicates that a task is executed at an interval of {interval} starting from {startTime}. startTime: the start time, which is a UNIX timestamp in seconds. interval: an ISO 8601 time interval. For example, PT1H indicates an interval of one hour, and P1D indicates an interval of one day.</para>
        /// 
        /// <b>Example:</b>
        /// <para>I|1729493847|P1D</para>
        /// </summary>
        [NameInMap("Schedule")]
        [Validation(Required=false)]
        public string Schedule { get; set; }

        /// <summary>
        /// <para>The throttling limit. This parameter is used only for data source analysis in the archiving feature. Do not use this parameter in other scenarios.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6:21:10240</para>
        /// </summary>
        [NameInMap("SpeedLimit")]
        [Validation(Required=false)]
        public string SpeedLimit { get; set; }

    }

}
