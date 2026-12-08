// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BDRC20230808.Models
{
    public class ListProtectionPolicyApplicationsRequest : TeaModel {
        /// <summary>
        /// <para>The application status. Valid values:</para>
        /// 
        /// <b>Example:</b>
        /// <para>FAILED</para>
        /// </summary>
        [NameInMap("ApplyStatus")]
        [Validation(Required=false)]
        public string ApplyStatus { get; set; }

        /// <summary>
        /// <para>The maximum number of records to return in this request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. If there is a next page, this field has a return value. If this parameter returns data, there is a next page. You can use the returned NextToken as a request parameter to retrieve the next page of data until the return value is Null, which indicates that all data has been retrieved.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cae**********699</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The resource type. Valid values:</para>
        /// 
        /// <b>Example:</b>
        /// <para>ACS::ECS::Instance</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

        /// <summary>
        /// <para>The type of the sub-protection policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ECS_AUTO_SNAPSHOT_POLICY</para>
        /// </summary>
        [NameInMap("SubProtectionPolicyType")]
        [Validation(Required=false)]
        public string SubProtectionPolicyType { get; set; }

        /// <summary>
        /// <para>The task ID. You can call DescribeTasks to query the task ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>t-0004d9ctt1ii********</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

    }

}
