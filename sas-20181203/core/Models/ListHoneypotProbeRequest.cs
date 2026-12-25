// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListHoneypotProbeRequest : TeaModel {
        /// <summary>
        /// <para>The page number of the returned page. Pages start from page <b>1</b>. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The name of the probe.</para>
        /// 
        /// <b>Example:</b>
        /// <para>probe-test</para>
        /// </summary>
        [NameInMap("DisplayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The language of the request and response. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese</description></item>
        /// <item><description><b>en</b>: English</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return on each page in a paging query. Default value: 20. If this parameter is left empty, 20 entries are returned on each page.</para>
        /// <remarks>
        /// <para>Do not leave this parameter empty.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The status of the probe. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>installed</b>: installed successfully</description></item>
        /// <item><description><b>install_failed</b>: installation failed</description></item>
        /// <item><description><b>online</b>: online</description></item>
        /// <item><description><b>offline</b>: offline</description></item>
        /// <item><description><b>unnormal</b>: service exception</description></item>
        /// <item><description><b>unprobe</b>: unauthorized</description></item>
        /// <item><description><b>uninstalling</b>: uninstalling</description></item>
        /// <item><description><b>uninstalled</b>: uninstalled successfully</description></item>
        /// <item><description><b>uninstall_failed</b>: uninstallation failed</description></item>
        /// <item><description><b>not_exist</b>: not installed</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>online</para>
        /// </summary>
        [NameInMap("ProbeStatus")]
        [Validation(Required=false)]
        public string ProbeStatus { get; set; }

        /// <summary>
        /// <para>The type of the probe. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>host_probe</b>: host probe</description></item>
        /// <item><description><b>vpc_black_hole_probe</b>: VPC blackhole probe</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>host_probe</para>
        /// </summary>
        [NameInMap("ProbeType")]
        [Validation(Required=false)]
        public string ProbeType { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

    }

}
