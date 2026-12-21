// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListManagedCollectorsRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of instances to return on the current page. Default value: 20. A value of 0 specifies the default value. A value greater than 100 is processed as 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>Filters instances by name. If this parameter is omitted, instances are not filtered by name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>production-otel-collector</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The pagination token. Do not specify this parameter in the first request. For subsequent requests, use the pagination token returned from the previous response, and keep the account, region, workspace, and filter conditions unchanged. An empty response indicates that no more pages exist. The example only demonstrates the encoding format. Do not construct the token in actual requests.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDptYy0wMTIzNDU2Nzg5YWJjZGVmMDEyMzQ1Njc4OWFiY2RlZg</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The instance status. Valid values: Creating, Running, Updating, Failed, Deleting, and Deleted. The status returned after an operation is accepted does not indicate that the asynchronous deployment or cleanup is complete.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Running</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The ID of the virtual private cloud (VPC). The VPC must be the same as that of the vSwitch and security group, and the region must match the instance region.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-uf6abcdefghijklmnopqr</para>
        /// </summary>
        [NameInMap("vpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

    }

}
