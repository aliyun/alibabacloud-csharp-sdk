// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20241212.Models
{
    public class UpdateDataSetRequest : TeaModel {
        /// <summary>
        /// <para>The dataset description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>lmftest desc</para>
        /// </summary>
        [NameInMap("DataSetDescription")]
        [Validation(Required=false)]
        public string DataSetDescription { get; set; }

        /// <summary>
        /// <para>The name of the uploaded dataset file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cloudsiem-dataset/1358117679873357_1743387731614.csv</para>
        /// </summary>
        [NameInMap("DataSetFileName")]
        [Validation(Required=false)]
        public string DataSetFileName { get; set; }

        /// <summary>
        /// <para>The dataset ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dataset-10iy8mbifnb4gniv****</para>
        /// </summary>
        [NameInMap("DataSetId")]
        [Validation(Required=false)]
        public string DataSetId { get; set; }

        /// <summary>
        /// <para>The dataset name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>lmftest</para>
        /// </summary>
        [NameInMap("DataSetName")]
        [Validation(Required=false)]
        public string DataSetName { get; set; }

        /// <summary>
        /// <para>The dataset status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: deleted</description></item>
        /// <item><description>1: enabled</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("DataSetStatus")]
        [Validation(Required=false)]
        public int? DataSetStatus { get; set; }

        /// <summary>
        /// <para>The types of IP addresses recognized by the recognizer.</para>
        /// </summary>
        [NameInMap("IpWhitelistRecognizers")]
        [Validation(Required=false)]
        public List<UpdateDataSetRequestIpWhitelistRecognizers> IpWhitelistRecognizers { get; set; }
        public class UpdateDataSetRequestIpWhitelistRecognizers : TeaModel {
            /// <summary>
            /// <para>The automatic recognition status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>enabled: enabled</description></item>
            /// <item><description>disabled: disabled</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>enabled</para>
            /// </summary>
            [NameInMap("AutoRecognizeStatus")]
            [Validation(Required=false)]
            public string AutoRecognizeStatus { get; set; }

            /// <summary>
            /// <para>The type of IP address recognized by the recognizer. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>sas_vulnerability_scanner_ip: the IP address of the Security Center web vulnerability scanner</description></item>
            /// <item><description>waf_back_source_ip: the back-to-origin IP addresses of Web Application Firewall (WAF)</description></item>
            /// <item><description>ddos_back_source_ip: the back-to-origin IP addresses of Anti-DDoS</description></item>
            /// <item><description>esa_back_source_ip: the back-to-origin node IP addresses of Edge Security Acceleration (ESA)</description></item>
            /// <item><description>ecs_public_ip: the public IP addresses of Elastic Computing Service (ECS) servers</description></item>
            /// <item><description>slb_public_ip: the public IP addresses of load balancing SLB instances</description></item>
            /// <item><description>vpc_eip: the elastic IP address (EIP)</description></item>
            /// <item><description>cdn_back_source_ip: the back-to-origin IP addresses of Content Delivery Network (CDN)</description></item>
            /// <item><description>ga_back_source_ip: the back-to-origin IP addresses of Global Accelerator (GA)</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>cdn_back_source_ip</para>
            /// </summary>
            [NameInMap("IpWhitelistRecognizerType")]
            [Validation(Required=false)]
            public string IpWhitelistRecognizerType { get; set; }

            /// <summary>
            /// <para>The recognition scope. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>current_account: the current account only</description></item>
            /// <item><description>rd_accounts: accounts in the resource directory</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>current_account</para>
            /// </summary>
            [NameInMap("RecognizeScope")]
            [Validation(Required=false)]
            public string RecognizeScope { get; set; }

        }

        /// <summary>
        /// <para>The language of the response message. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b> (default): Chinese</description></item>
        /// <item><description><b>en</b>: English</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The region of the data management center for threat analysis. Select the region of the management center based on the region where your assets are located. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>cn-hangzhou: Assets are located in the Chinese mainland.</description></item>
        /// <item><description>ap-southeast-1: Assets are located outside the Chinese mainland.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the member whose perspective the administrator assumes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>113091674488****</para>
        /// </summary>
        [NameInMap("RoleFor")]
        [Validation(Required=false)]
        public long? RoleFor { get; set; }

    }

}
