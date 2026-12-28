// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListMissionsRequest : TeaModel {
        /// <summary>
        /// <para>The name of the digital employee. If you specify a non-empty value, missions are filtered by exact match of the name. If you omit this parameter or specify an empty string, missions are not filtered by digital employee.</para>
        /// 
        /// <b>Example:</b>
        /// <para>custom-emp</para>
        /// </summary>
        [NameInMap("digitalEmployeeName")]
        [Validation(Required=false)]
        public string DigitalEmployeeName { get; set; }

        /// <summary>
        /// <para>The maximum number of missions to return per page. Minimum value: 1. Maximum value: 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination cursor. You can omit this parameter for the first query. To query the next page, pass the nextToken value from the previous response as is.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pY4F9_xA2-Vw1Q6R3s0nBA</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
