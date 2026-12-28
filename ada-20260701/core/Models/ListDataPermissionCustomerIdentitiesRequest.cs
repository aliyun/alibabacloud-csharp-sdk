// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class ListDataPermissionCustomerIdentitiesRequest : TeaModel {
        /// <summary>
        /// <para>Specify either this parameter or IntegrationId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>conn_01j8example001</para>
        /// </summary>
        [NameInMap("ConnectorId")]
        [Validation(Required=false)]
        public string ConnectorId { get; set; }

        /// <summary>
        /// <para>Optional. Filters by department or custom group. A value of <b>ungrouped</b> indicates ungrouped.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a1b2c3d4</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public string GroupId { get; set; }

        /// <summary>
        /// <para>Specify either this parameter or ConnectorId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dpint_01j8example001</para>
        /// </summary>
        [NameInMap("IntegrationId")]
        [Validation(Required=false)]
        public string IntegrationId { get; set; }

        /// <summary>
        /// <para>Optional. Performs a full text search by ADA ID, member name, DPI engine account, or business system user ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>084102</para>
        /// </summary>
        [NameInMap("Keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>Optional. Valid values: all (all members), mapped (bound members), and unmapped (unbound members).</para>
        /// 
        /// <b>Example:</b>
        /// <para>mapped</para>
        /// </summary>
        [NameInMap("MappingStatus")]
        [Validation(Required=false)]
        public string MappingStatus { get; set; }

        /// <summary>
        /// <para>Minimum value: 1. Default value: 100. If the value exceeds 100, it is processed as 100. Explicitly passing 0 results in a parameter error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>Do not pass this parameter for the first request. For subsequent requests, pass the value returned from the previous page and keep the filter conditions consistent. An empty string indicates the last page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJvZmZzZXQiOjIwfQ</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Optional. Specifies the business user table used to view the binding status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dpus_01j8example001</para>
        /// </summary>
        [NameInMap("UserSourceId")]
        [Validation(Required=false)]
        public string UserSourceId { get; set; }

    }

}
