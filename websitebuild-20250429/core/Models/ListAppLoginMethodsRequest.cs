// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class ListAppLoginMethodsRequest : TeaModel {
        /// <summary>
        /// <para>Required. The Wanxiaozhi business instance ID. The ID must be 1 to 128 characters in length and can contain letters, digits, underscores, periods, colons, and hyphens.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WS20261206090000000001</para>
        /// </summary>
        [NameInMap("BizId")]
        [Validation(Required=false)]
        public string BizId { get; set; }

        /// <summary>
        /// <para>The reserved pagination field. This operation returns all valid logon methods for the instance at once. Omit this parameter when you call this operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The reserved pagination cursor field. This operation does not require pagination. Omit this parameter when you call this operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>page-cursor-example-001</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
