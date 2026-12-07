// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.NAS20170626.Models
{
    public class DescribeFileSystemsRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the file system.</para>
        /// <list type="bullet">
        /// <item><description>General-purpose NAS: 31a8e4****.</description></item>
        /// <item><description>Extreme NAS: must start with extreme-, for example, extreme-0015****.</description></item>
        /// <item><description>Cloud Paralleled File System (CPFS) (locally redundant edition): must start with cpfs-, for example, cpfs-125487****.</description></item>
        /// <item><description>CPFS SE (zone-redundant edition): must start with cpfsse-, for example, cpfsse-022c71b134****.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>31a8e4****</para>
        /// </summary>
        [NameInMap("FileSystemId")]
        [Validation(Required=false)]
        public string FileSystemId { get; set; }

        /// <summary>
        /// <para>The type of the file system.</para>
        /// <para>Valid values:</para>
        /// <list type="bullet">
        /// <item><description>all (default): Queries all types.</description></item>
        /// <item><description>standard: General-purpose NAS.</description></item>
        /// <item><description>extreme: Extreme NAS.</description></item>
        /// <item><description>cpfs: Cloud Parallel File Storage (locally redundant edition).</description></item>
        /// <item><description>cpfsse: Cloud Parallel File Storage SE (zone-redundant edition).</description></item>
        /// </list>
        /// <remarks>
        /// <para>To query multiple types, separate them with commas.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>standard</para>
        /// </summary>
        [NameInMap("FileSystemType")]
        [Validation(Required=false)]
        public string FileSystemType { get; set; }

        /// <summary>
        /// <para>The page number of the file system list.</para>
        /// <para>Starting value (default): 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of file systems to return on each page for a paged query.</para>
        /// <para>Valid values for paging: 1 to 100.</para>
        /// <para>Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the resource group.</para>
        /// <para>You can view the resource group ID in the <a href="https://resourcemanager.console.aliyun.com/resource-groups?">Resource Management console</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfmwavnfef****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The storage type. Currently, only the specifications of CPFS for Lingjun are supported for a filtered query. Other file system types are not supported. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>bm_advance_400</description></item>
        /// <item><description>bm_advance_400_large</description></item>
        /// <item><description>bm_advance_new</description></item>
        /// <item><description>bm_advance_100</description></item>
        /// <item><description>cpfslight_100</description></item>
        /// <item><description>bm_p100_stepsize_300</description></item>
        /// <item><description>bm_p400_stepsize_1</description></item>
        /// <item><description>bm_p400_stepsize_300</description></item>
        /// </list>
        /// <para>You can specify multiple specifications at the same time. Separate multiple specifications with commas. Example: bm_advance_400,bm_advance_new.</para>
        /// 
        /// <b>Example:</b>
        /// <para>bm_advance_400</para>
        /// </summary>
        [NameInMap("StorageType")]
        [Validation(Required=false)]
        public string StorageType { get; set; }

        /// <summary>
        /// <para>The tags.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<DescribeFileSystemsRequestTag> Tag { get; set; }
        public class DescribeFileSystemsRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key.</para>
            /// <para>Limits:</para>
            /// <list type="bullet">
            /// <item><description>Valid values of N: 1 to 20.</description></item>
            /// <item><description>Maximum length: 128 characters.</description></item>
            /// <item><description>Cannot start with <c>aliyun</c> or <c>acs:</c>.</description></item>
            /// <item><description>Cannot contain <c>http://</c> or <c>https://</c>.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>testKey</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value.</para>
            /// <para>Limits:</para>
            /// <list type="bullet">
            /// <item><description>Valid values of N: 1 to 20.</description></item>
            /// <item><description>Maximum length: 128 characters.</description></item>
            /// <item><description>Cannot start with <c>aliyun</c> or <c>acs:</c>.</description></item>
            /// <item><description>Cannot contain <c>http://</c> or <c>https://</c>.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>testValue</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The ID of the virtual private cloud (VPC).</para>
        /// <para>The VPC must be the same as that of the Elastic Computing Service (ECS) server to which you want to mount the file system.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-bp1sevsgtqvk5gxbl****</para>
        /// </summary>
        [NameInMap("VpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

    }

}
