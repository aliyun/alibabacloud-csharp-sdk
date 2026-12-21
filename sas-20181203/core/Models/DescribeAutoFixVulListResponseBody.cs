// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeAutoFixVulListResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code. A value of <b>200</b> indicates success. Any other value indicates failure. You can use this field to determine the cause of the failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The data object returned in the response, which includes pagination information (PageInfo) and a list of vulnerability records (VulRecords).</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DescribeAutoFixVulListResponseBodyData Data { get; set; }
        public class DescribeAutoFixVulListResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The pagination information object. Fields may be empty in scenarios with no results, such as when no matching batches are found or the Uuid is empty.</para>
            /// </summary>
            [NameInMap("PageInfo")]
            [Validation(Required=false)]
            public DescribeAutoFixVulListResponseBodyDataPageInfo PageInfo { get; set; }
            public class DescribeAutoFixVulListResponseBodyDataPageInfo : TeaModel {
                /// <summary>
                /// <para>The actual number of vulnerability entries returned on the current page.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Count")]
                [Validation(Required=false)]
                public int? Count { get; set; }

                /// <summary>
                /// <para>The page number of the current page. Pages start from 1. Default value: 1. The value is 0 in empty result scenarios, such as when no matching vulnerability IDs are found.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("CurrentPage")]
                [Validation(Required=false)]
                public int? CurrentPage { get; set; }

                /// <summary>
                /// <para>The token for the next page. This token is returned when the current page is full and is the DES-encrypted ciphertext (in hexadecimal format) of the ID (PrimaryId) of the last vulnerability record on the current page. An empty value is returned if the page is not full or the list is empty. Note: The NextToken request parameter for this API is reserved and not consumed. This output value cannot be used for further pagination in this API. Use CurrentPage and PageSize for pagination.</para>
                /// 
                /// <b>Example:</b>
                /// <para>E17B501887A2D3AA5E8360A6EFA3B***</para>
                /// </summary>
                [NameInMap("NextToken")]
                [Validation(Required=false)]
                public string NextToken { get; set; }

                /// <summary>
                /// <para>The number of vulnerability entries displayed per page during a paging query. Default value: 20. Maximum value: 1000.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("PageSize")]
                [Validation(Required=false)]
                public int? PageSize { get; set; }

                /// <summary>
                /// <para>The total number of vulnerabilities that meet the query conditions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("TotalCount")]
                [Validation(Required=false)]
                public int? TotalCount { get; set; }

            }

            /// <summary>
            /// <para>The list of vulnerability records. Each item represents a CVE (Linux software) vulnerability record for the server, including the status, fix progress, fix necessity, extended information, and server and container information. This list includes only vulnerabilities covered by automatic fix batches and with a status of 1, 2, 4, 6, 7, or 8.</para>
            /// </summary>
            [NameInMap("VulRecords")]
            [Validation(Required=false)]
            public List<DescribeAutoFixVulListResponseBodyDataVulRecords> VulRecords { get; set; }
            public class DescribeAutoFixVulListResponseBodyDataVulRecords : TeaModel {
                /// <summary>
                /// <para>The alias of the vulnerability, which is the title of the Security notices. If the requested language is Chinese (zh) and a Chinese risk description exists, the Chinese description overwrites this field. If no advisory is available, the value backoffs to the &quot;CVE ID: title&quot; format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RHSA-2019:0230-Important: polkit security update</para>
                /// </summary>
                [NameInMap("AliasName")]
                [Validation(Required=false)]
                public string AliasName { get; set; }

                /// <summary>
                /// <para>The Security Center authorization edition bound to the asset. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>1</b>: Free Edition.</description></item>
                /// <item><description><b>6</b>: Anti-virus Edition.</description></item>
                /// <item><description><b>5</b>: Premium Edition.</description></item>
                /// <item><description><b>3</b>: Enterprise Edition.</description></item>
                /// <item><description><b>7</b>: Ultimate Edition.</description></item>
                /// <item><description><b>8</b>: Multi-edition.</description></item>
                /// <item><description><b>10</b>: Value-added Service Edition.</description></item>
                /// <item><description><b>33</b>: Free Enterprise Edition.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("AuthVersion")]
                [Validation(Required=false)]
                public string AuthVersion { get; set; }

                /// <summary>
                /// <para>Indicates whether the asset is bound to an authorization. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Bound.</description></item>
                /// <item><description><b>false</b>: Unbound. The authorization is not purchased.</description></item>
                /// </list>
                /// </summary>
                [NameInMap("Bind")]
                [Validation(Required=false)]
                public bool? Bind { get; set; }

                /// <summary>
                /// <para>The extended information object of the vulnerability, which is parsed from the extended content string of the vulnerability record. For CVE records, the content includes the list of CVE IDs (CveList), the list of vulnerable RPM packages (RpmEntityList), operating system information, and the fix necessity score factors (Necessity).</para>
                /// </summary>
                [NameInMap("ExtendContentJson")]
                [Validation(Required=false)]
                public DescribeAutoFixVulListResponseBodyDataVulRecordsExtendContentJson ExtendContentJson { get; set; }
                public class DescribeAutoFixVulListResponseBodyDataVulRecordsExtendContentJson : TeaModel {
                    /// <summary>
                    /// <para>The absolute path of the package or file related to the vulnerability. This is used for Web-CMS and application vulnerability fix records. Shared schema key: This key is typically not output for CVE records in this API. The example is provided only for reference of the field format.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>/roo/www/web</para>
                    /// </summary>
                    [NameInMap("AbsolutePath")]
                    [Validation(Required=false)]
                    public string AbsolutePath { get; set; }

                    /// <summary>
                    /// <para>The name or alias of the vulnerability within the extended information. The semantics are the same as those of VulRecords.AliasName. Shared schema key: This key is typically not output for CVE records in this API. The example is provided only for reference of the field format.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>RHSA-2019:0230-Important: polkit security update</para>
                    /// </summary>
                    [NameInMap("AliasName")]
                    [Validation(Required=false)]
                    public string AliasName { get; set; }

                    /// <summary>
                    /// <para>The list of CVE IDs associated with the vulnerability. These are the CVE inputs used to calculate the fix necessity.</para>
                    /// </summary>
                    [NameInMap("CveList")]
                    [Validation(Required=false)]
                    public List<string> CveList { get; set; }

                    /// <summary>
                    /// <para>The description text of the vulnerability, such as the kernel version description. Shared schema key: This key is typically not output for CVE records in this API. The example is provided only for reference of the field format.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>kernel version:5.10.84-10.2.al8.x86_64</para>
                    /// </summary>
                    [NameInMap("Description")]
                    [Validation(Required=false)]
                    public string Description { get; set; }

                    /// <summary>
                    /// <para>The verification signature or PoC echo text for emergency vulnerabilities. Shared schema key for emergency and application vulnerability scenarios: This key is typically not output for CVE records in this API.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>com.xxl.rpc.util.XxlRpcException: xxl-rpc request data is empty.\n\tat com.xxl.rpc.remoting.net.impl.servlet.serve&quot;</para>
                    /// </summary>
                    [NameInMap("EmgProof")]
                    [Validation(Required=false)]
                    public string EmgProof { get; set; }

                    /// <summary>
                    /// <para>The public IP address of the asset associated with the vulnerability, which is the original IP address reported by the collection agent. Shared schema key for application vulnerability scenarios: This key is typically not output for CVE records in this API.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1.2.XX.XX</para>
                    /// </summary>
                    [NameInMap("Ip")]
                    [Validation(Required=false)]
                    public string Ip { get; set; }

                    /// <summary>
                    /// <para>The timestamp when the vulnerability was last detected. This is a redundant field within the extended information, and the semantics are the same as those of VulRecords.LastTs. The value is in milliseconds. Shared schema key: This key is typically not output for CVE records in this API. The example is provided only for reference of the field format.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1620404763000</para>
                    /// </summary>
                    [NameInMap("LastTs")]
                    [Validation(Required=false)]
                    public long? LastTs { get; set; }

                    /// <summary>
                    /// <para>The score factor object for the vulnerability fix necessity. The total score is calculated as follows: TotalScore = max(CVSS3 score × disclosure decay factor) × environment factor × asset importance factor.</para>
                    /// </summary>
                    [NameInMap("Necessity")]
                    [Validation(Required=false)]
                    public DescribeAutoFixVulListResponseBodyDataVulRecordsExtendContentJsonNecessity Necessity { get; set; }
                    public class DescribeAutoFixVulListResponseBodyDataVulRecordsExtendContentJsonNecessity : TeaModel {
                        /// <summary>
                        /// <para>The asset importance factor. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><b>0.5</b>: Test asset.</description></item>
                        /// <item><description><b>1.0</b>: General asset. This is the default value.</description></item>
                        /// <item><description><b>1.5</b>: Important asset.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1.0</para>
                        /// </summary>
                        [NameInMap("AssetsFactor")]
                        [Validation(Required=false)]
                        public string AssetsFactor { get; set; }

                        /// <summary>
                        /// <para>The CVSS factor. This is the CVSS3 base score (0 to 10) of the associated CVE that participates in the maximum product calculation. The CVE that maximizes the product of the CVSS3 score and the disclosure decay factor is selected.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>7.8</para>
                        /// </summary>
                        [NameInMap("CvssFactor")]
                        [Validation(Required=false)]
                        public string CvssFactor { get; set; }

                        /// <summary>
                        /// <para>The environment factor. Default value: 1.0. The value is 1.5 if the server has Internet connections (the number of connections is greater than 0).</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1.0</para>
                        /// </summary>
                        [NameInMap("EnviromentFactor")]
                        [Validation(Required=false)]
                        public string EnviromentFactor { get; set; }

                        /// <summary>
                        /// <para>Indicates whether the vulnerability fix recommendation score has been calculated. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><b>0</b>: Not calculated.</description></item>
                        /// <item><description><b>1</b>: Calculated.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("IsCalc")]
                        [Validation(Required=false)]
                        public string IsCalc { get; set; }

                        /// <summary>
                        /// <para>The calculation status of the necessity score. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description><b>none</b>: No score generated. This is the default value.</description></item>
                        /// <item><description><b>pending</b>: Waiting for calculation.</description></item>
                        /// <item><description><b>normal</b>: Normal. The score is calculated.</description></item>
                        /// <item><description><b>miss</b>: Score data is missing.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>normal</para>
                        /// </summary>
                        [NameInMap("Status")]
                        [Validation(Required=false)]
                        public string Status { get; set; }

                        /// <summary>
                        /// <para>The disclosure decay factor of the vulnerability. This factor is calculated based on the number of days from the vulnerability disclosure date and the PoC publication date to the current date. A combined sigmoid and Weibull formula is used. If both dates are available, the average is used. If only one date is available, the single value is used. If neither date is available, no calculation is performed.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1.0</para>
                        /// </summary>
                        [NameInMap("TimeFactor")]
                        [Validation(Required=false)]
                        public string TimeFactor { get; set; }

                        /// <summary>
                        /// <para>The urgency score for fixing the vulnerability. The score is calculated as follows: max(CVSS3 score × disclosure decay factor) × environment factor × asset importance factor. Grading: If the score is greater than or equal to the high threshold, the priority is asap (high-priority vulnerability). If the score is greater than or equal to the low threshold, the priority is later (medium-priority vulnerability). Otherwise, the priority is nntf (low-priority vulnerability). The thresholds can be adjusted through server configurations. When the score is stored in the database, it is multiplied by 100 for actual risk determination. A score of 1350 or higher, which corresponds to 13.5, indicates an actual risk.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>7.8</para>
                        /// </summary>
                        [NameInMap("TotalScore")]
                        [Validation(Required=false)]
                        public string TotalScore { get; set; }

                    }

                    /// <summary>
                    /// <para>The name of the operating system. Valid values: debian, ubuntu, asia, rhel, redhat, centos, ali, neokylin, suse, aliyun, and alpine.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>centos</para>
                    /// </summary>
                    [NameInMap("Os")]
                    [Validation(Required=false)]
                    public string Os { get; set; }

                    /// <summary>
                    /// <para>The description of the operating system version, such as CentOS major version 7.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>7</para>
                    /// </summary>
                    [NameInMap("OsRelease")]
                    [Validation(Required=false)]
                    public string OsRelease { get; set; }

                    /// <summary>
                    /// <para>The ID of the vulnerability record, which is a redundant primary key within the extended information. The semantics are the same as those of VulRecords.PrimaryId. Shared schema key: This key is typically not output for CVE records in this API. The example is provided only for reference of the field format.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>111</para>
                    /// </summary>
                    [NameInMap("PrimaryId")]
                    [Validation(Required=false)]
                    public long? PrimaryId { get; set; }

                    /// <summary>
                    /// <para>The list of vulnerable RPM packages. Each item includes the package name, version, path, hit details, and fix command.</para>
                    /// </summary>
                    [NameInMap("RpmEntityList")]
                    [Validation(Required=false)]
                    public List<DescribeAutoFixVulListResponseBodyDataVulRecordsExtendContentJsonRpmEntityList> RpmEntityList { get; set; }
                    public class DescribeAutoFixVulListResponseBodyDataVulRecordsExtendContentJsonRpmEntityList : TeaModel {
                        /// <summary>
                        /// <para>The container name. This is an extended key reported by the collection agent and is common in application and component vulnerability scenarios. This key is typically not output for CVE records in this API.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>k8s_67895c4_xxx</para>
                        /// </summary>
                        [NameInMap("ContainerName")]
                        [Validation(Required=false)]
                        public string ContainerName { get; set; }

                        /// <summary>
                        /// <para>The extended information of the vulnerable package. This is a JSON string containing component detection flags reported by the collection agent, such as log4j check items. This key is typically not output for CVE records in this API.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>{&quot;msg_no_lookups_configured_CVE_2021_44228&quot;: &quot;false&quot;, &quot;jndi_class_not_exist&quot;: &quot;false&quot;}</para>
                        /// </summary>
                        [NameInMap("ExtendField")]
                        [Validation(Required=false)]
                        public string ExtendField { get; set; }

                        /// <summary>
                        /// <para>The full version number of the package, including the release number such as the el7 suffix.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3.10.0-693.2.2.el7</para>
                        /// </summary>
                        [NameInMap("FullVersion")]
                        [Validation(Required=false)]
                        public string FullVersion { get; set; }

                        /// <summary>
                        /// <para>The image name. This is an extended key reported by the collection agent and is common in container and image scanning scenarios. This key is typically not output for CVE records in this API.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>registry_387ytb_xxx</para>
                        /// </summary>
                        [NameInMap("ImageName")]
                        [Validation(Required=false)]
                        public string ImageName { get; set; }

                        /// <summary>
                        /// <para>The detailed information about the vulnerability hit, which is the description text of the version comparison hit.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>python-perf version less than 0:3.10.0-693.21.1.el7</para>
                        /// </summary>
                        [NameInMap("MatchDetail")]
                        [Validation(Required=false)]
                        public string MatchDetail { get; set; }

                        /// <summary>
                        /// <para>The list of rule hits, which is a deduplicated set of character strings.</para>
                        /// </summary>
                        [NameInMap("MatchList")]
                        [Validation(Required=false)]
                        public List<string> MatchList { get; set; }

                        /// <summary>
                        /// <para>The name of the RPM package.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>python-perf</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>The path where the vulnerable software is located.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>/usr/lib64/python2.7/site-packages</para>
                        /// </summary>
                        [NameInMap("Path")]
                        [Validation(Required=false)]
                        public string Path { get; set; }

                        /// <summary>
                        /// <para>The process ID. This is an extended key reported by the collection agent and is common in application and component vulnerability scenarios. This key is typically not output for CVE records in this API.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>8664</para>
                        /// </summary>
                        [NameInMap("Pid")]
                        [Validation(Required=false)]
                        public string Pid { get; set; }

                        /// <summary>
                        /// <para>The fix command, which is the package upgrade command. The format is similar to yum update <package_name>. For Ubuntu systems with tag=oval, the server regenerates this command when the switch is enabled.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>*** update python-perf</para>
                        /// </summary>
                        [NameInMap("UpdateCmd")]
                        [Validation(Required=false)]
                        public string UpdateCmd { get; set; }

                        /// <summary>
                        /// <para>The version number of the vulnerable package. This is the major version, which is different from the full version in FullVersion.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3.10.0</para>
                        /// </summary>
                        [NameInMap("Version")]
                        [Validation(Required=false)]
                        public string Version { get; set; }

                    }

                    /// <summary>
                    /// <para>The vulnerability status in string format. The enumeration semantics are the same as those of VulRecords.Status. Shared schema key: This key is typically not output for CVE records in this API. The example is provided only for reference of the field format.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("Status")]
                    [Validation(Required=false)]
                    public string Status { get; set; }

                    /// <summary>
                    /// <para>The vulnerability tag within the extended information. The semantics are the same as those of VulRecords.Tag (oval or custom). Shared schema key: This key is typically not output for CVE records in this API. The example is provided only for reference of the field format.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>oval</para>
                    /// </summary>
                    [NameInMap("Tag")]
                    [Validation(Required=false)]
                    public string Tag { get; set; }

                    /// <summary>
                    /// <para>The vulnerability address, which is the target URL for application vulnerabilities. Shared schema key for application vulnerability scenarios: This key is typically not output for CVE records in this API.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para><a href="http://39.99.XX.XX:30005/toLogin">http://39.99.XX.XX:30005/toLogin</a></para>
                    /// </summary>
                    [NameInMap("Target")]
                    [Validation(Required=false)]
                    public string Target { get; set; }

                }

                /// <summary>
                /// <para>The timestamp when the vulnerability was first detected. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1554189334000</para>
                /// </summary>
                [NameInMap("FirstTs")]
                [Validation(Required=false)]
                public long? FirstTs { get; set; }

                /// <summary>
                /// <para>The ID of the group to which the asset belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>281801</para>
                /// </summary>
                [NameInMap("GroupId")]
                [Validation(Required=false)]
                public int? GroupId { get; set; }

                /// <summary>
                /// <para>The image information in the format of image repository address:tag. This field is not populated for the CVE (host Linux software vulnerability) path of this API and is always empty. The example is provided only for reference of the field format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>registry-cn-<b>-vpc.ack.</b>.com/acs/ack-node-problem-detector:v0.8.16-8ed7053-**</para>
                /// </summary>
                [NameInMap("Image")]
                [Validation(Required=false)]
                public string Image { get; set; }

                /// <summary>
                /// <para>The ID of the asset instance, which is the ECS instance ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>i-bp18t***</para>
                /// </summary>
                [NameInMap("InstanceId")]
                [Validation(Required=false)]
                public string InstanceId { get; set; }

                /// <summary>
                /// <para>The name of the asset instance, which is the server name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>testInstance</para>
                /// </summary>
                [NameInMap("InstanceName")]
                [Validation(Required=false)]
                public string InstanceName { get; set; }

                /// <summary>
                /// <para>The public IP address of the asset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1.2.XX.XX</para>
                /// </summary>
                [NameInMap("InternetIp")]
                [Validation(Required=false)]
                public string InternetIp { get; set; }

                /// <summary>
                /// <para>The private IP address of the asset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1.2.XX.XX</para>
                /// </summary>
                [NameInMap("IntranetIp")]
                [Validation(Required=false)]
                public string IntranetIp { get; set; }

                /// <summary>
                /// <para>The ID of the cluster associated with the container. This field is populated only when the vulnerability record is associated with a container (containerId is not empty). It is empty for non-container vulnerabilities.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c863dc93bed3843de9934d4346dc4****</para>
                /// </summary>
                [NameInMap("K8sClusterId")]
                [Validation(Required=false)]
                public string K8sClusterId { get; set; }

                /// <summary>
                /// <para>The namespace associated with the container. This field is populated only when the vulnerability record is associated with a container. It is empty for non-container vulnerabilities.</para>
                /// 
                /// <b>Example:</b>
                /// <para>default</para>
                /// </summary>
                [NameInMap("K8sNamespace")]
                [Validation(Required=false)]
                public string K8sNamespace { get; set; }

                /// <summary>
                /// <para>Instance ID of the node associated with the container, which is instance ID of the ECS instance where the container resides. This field is populated only when the vulnerability record is associated with a container. It is empty for non-container vulnerabilities.</para>
                /// 
                /// <b>Example:</b>
                /// <para>i-bp1ifm6suw9mnbsr****</para>
                /// </summary>
                [NameInMap("K8sNodeId")]
                [Validation(Required=false)]
                public string K8sNodeId { get; set; }

                /// <summary>
                /// <para>The name of the node associated with the container. This field is populated only when the vulnerability record is associated with a container. It is empty for non-container vulnerabilities.</para>
                /// 
                /// <b>Example:</b>
                /// <para>deployment-riskai-7b67d68975-m****</para>
                /// </summary>
                [NameInMap("K8sNodeName")]
                [Validation(Required=false)]
                public string K8sNodeName { get; set; }

                /// <summary>
                /// <para>The name of the pod associated with the container. This field is populated only when the vulnerability record is associated with a container. It is empty for non-container vulnerabilities.</para>
                /// 
                /// <b>Example:</b>
                /// <para>deployment-riskai-7b67d68975-m****</para>
                /// </summary>
                [NameInMap("K8sPodName")]
                [Validation(Required=false)]
                public string K8sPodName { get; set; }

                /// <summary>
                /// <para>The timestamp when the vulnerability was last detected. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1620404763000</para>
                /// </summary>
                [NameInMap("LastTs")]
                [Validation(Required=false)]
                public long? LastTs { get; set; }

                /// <summary>
                /// <para>The timestamp when the vulnerability status was modified. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1620404763000</para>
                /// </summary>
                [NameInMap("ModifyTs")]
                [Validation(Required=false)]
                public long? ModifyTs { get; set; }

                /// <summary>
                /// <para>The vulnerability name, which is the OVAL definition ID. The format is similar to oval:com.redhat.rhsa:def:YYYYNNNN.</para>
                /// 
                /// <b>Example:</b>
                /// <para>oval:com.redhat.rhsa:def:20170574</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The namespace in image or Kubernetes module vulnerability scenarios. This field is not populated for the CVE (host Linux software vulnerability) path of this API and is always empty. The example is provided only for reference of the field format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>kube-system</para>
                /// </summary>
                [NameInMap("Namespace")]
                [Validation(Required=false)]
                public string Namespace { get; set; }

                /// <summary>
                /// <para>The necessity level for fixing the vulnerability. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>asap</b>: High-priority vulnerability.</description></item>
                /// <item><description><b>later</b>: Medium-priority vulnerability.</description></item>
                /// <item><description><b>nntf</b>: Low-priority vulnerability.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>asap</para>
                /// </summary>
                [NameInMap("Necessity")]
                [Validation(Required=false)]
                public string Necessity { get; set; }

                /// <summary>
                /// <para>Indicates whether the Security Center agent on the asset is online. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Online.</description></item>
                /// <item><description><b>false</b>: Offline.</description></item>
                /// </list>
                /// </summary>
                [NameInMap("Online")]
                [Validation(Required=false)]
                public bool? Online { get; set; }

                /// <summary>
                /// <para>The name of the asset operating system, such as CentOS 7.2 64-bit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>CentOS 7.2 64-bit</para>
                /// </summary>
                [NameInMap("OsName")]
                [Validation(Required=false)]
                public string OsName { get; set; }

                /// <summary>
                /// <para>The operating system type of the asset. Note that the field name may be misleading, as it represents the system type rather than the version number. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>linux</b>: Linux.</description></item>
                /// <item><description><b>win</b>: Windows. The server normalizes &quot;windows&quot; to &quot;win&quot;.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>linux</para>
                /// </summary>
                [NameInMap("OsVersion")]
                [Validation(Required=false)]
                public string OsVersion { get; set; }

                /// <summary>
                /// <para>The ID of the vulnerability record, which is the primary key of the vulnerability record table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>101162078</para>
                /// </summary>
                [NameInMap("PrimaryId")]
                [Validation(Required=false)]
                public long? PrimaryId { get; set; }

                /// <summary>
                /// <para>The percentage of the vulnerability fix progress. Valid values range from 0 to 100. The value is 0 when the status is Fixing or Verifying (status 4 or 6) and an active fix batch exists. Otherwise, the value increases linearly from 0 to 99 in 8-minute windows starting from the time the status was modified. The value is always 100 for other statuses.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("Progress")]
                [Validation(Required=false)]
                public int? Progress { get; set; }

                /// <summary>
                /// <para>Specifies whether the vulnerability rule supports Runtime Application Self-Protection (RASP) real-time protection. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>1</b>: Supported.</description></item>
                /// <item><description><b>0</b>: Not supported.
                /// This field is not populated for the CVE vulnerability path in this API and is always the default value 0.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("RaspDefend")]
                [Validation(Required=false)]
                public int? RaspDefend { get; set; }

                /// <summary>
                /// <para>The real-time Defense mode of the RASP client. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>0</b>: Unprotected.</description></item>
                /// <item><description><b>1</b>: Monitoring.</description></item>
                /// <item><description><b>2</b>: Block.</description></item>
                /// <item><description><b>3</b>: Disabled.
                /// No padding is applied to this field for the CVE (host Linux software vulnerability) path in this API, and it is always empty. The example is provided only for reference of the field pattern.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("RaspStatus")]
                [Validation(Required=false)]
                public int? RaspStatus { get; set; }

                /// <summary>
                /// <para>Indicates whether the vulnerability poses a real risk. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Yes. The vulnerability is not an image vulnerability and the fix priority score is greater than or equal to 13.5.</description></item>
                /// <item><description><b>false</b>: No.</description></item>
                /// </list>
                /// </summary>
                [NameInMap("RealRisk")]
                [Validation(Required=false)]
                public bool? RealRisk { get; set; }

                /// <summary>
                /// <para>The region ID of the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("RegionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                /// <summary>
                /// <para>The list of CVE IDs associated with the vulnerability. Multiple IDs are separated by commas (,).</para>
                /// 
                /// <b>Example:</b>
                /// <para>CVE-2017-7518,CVE-2017-12188</para>
                /// </summary>
                [NameInMap("Related")]
                [Validation(Required=false)]
                public string Related { get; set; }

                /// <summary>
                /// <para>The timestamp when the vulnerability was fixed. The value is a UNIX timestamp in milliseconds. This field is populated only when the fix is initiated from the console.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1541207563000</para>
                /// </summary>
                [NameInMap("RepairTs")]
                [Validation(Required=false)]
                public long? RepairTs { get; set; }

                /// <summary>
                /// <para>The return code of the fix operation. A value of <b>0</b> indicates a successful fix. A non-zero value indicates a failure code. Known failure codes include: 202 (check timeout), 8038 or 9003 (version mismatch), 9000 (incomplete fix information), 9001 (package not ready), 9002 (execution timeout), 9004 (communication failure), 9005 (system version too low), 9006 (fix exception), 9007 (retry timeout), and 9008 (RPM collection timeout). The pre-check success code is 8888. The pre_ prefix is removed during display.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("ResultCode")]
                [Validation(Required=false)]
                public string ResultCode { get; set; }

                /// <summary>
                /// <para>The return message of the fix operation, which corresponds to the ResultCode. Example: timeout.</para>
                /// 
                /// <b>Example:</b>
                /// <para>timeout</para>
                /// </summary>
                [NameInMap("ResultMessage")]
                [Validation(Required=false)]
                public string ResultMessage { get; set; }

                /// <summary>
                /// <para>The vulnerability rule tag, such as <b>AI</b> (AI component vulnerabilities). This field is not populated for the CVE (host Linux software vulnerability) path of this API and is always empty. The example is provided only for reference of the field format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>AI</para>
                /// </summary>
                [NameInMap("RuleTag")]
                [Validation(Required=false)]
                public string RuleTag { get; set; }

                /// <summary>
                /// <para>The vulnerability status. This API returns only the following valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>1</b>: Unfixed.</description></item>
                /// <item><description><b>2</b>: Fix failed.</description></item>
                /// <item><description><b>4</b>: Fixing.</description></item>
                /// <item><description><b>6</b>: Verifying.</description></item>
                /// <item><description><b>7</b>: Fixed.</description></item>
                /// <item><description><b>8</b>: Fixed and pending restart.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public int? Status { get; set; }

                /// <summary>
                /// <para>The vulnerability label, which indicates the source of the matching pattern. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>oval</b>: system vulnerability matched by using the OVAL pattern.</description></item>
                /// <item><description><b>custom</b>: Vulnerabilities matched by using the custom pattern.
                /// This field can be empty for vulnerabilities from other sources or historical data.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>oval</para>
                /// </summary>
                [NameInMap("Tag")]
                [Validation(Required=false)]
                public string Tag { get; set; }

                /// <summary>
                /// <para>The vulnerability type. This value is fixed as <b>cve</b> (Linux software vulnerability) for this API.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cve</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The UUID of the asset instance (server), which is the same as the Uuid request parameter.</para>
                /// 
                /// <b>Example:</b>
                /// <para>04c56617-23fc-43a5-ab9b-****</para>
                /// </summary>
                [NameInMap("Uuid")]
                [Validation(Required=false)]
                public string Uuid { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the request. This unique identifier is generated by Alibaba Cloud for the request and can be used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2F26AB2A-1075-488F-8472-40E5DB486ACC</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the API call is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The API call is successful.</description></item>
        /// <item><description><b>false</b>: The API call failed.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
