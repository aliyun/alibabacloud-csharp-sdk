// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListIncidentTimelinesRequest : TeaModel {
        /// <summary>
        /// <para>Filters the incident timeline records by change type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>IncidentCreation: incident creation</description></item>
        /// <item><description>EventAssociation: event association</description></item>
        /// <item><description>IncidentAcknowledgement: incident acknowledgement</description></item>
        /// <item><description>IncidentResolution: incident resolution</description></item>
        /// <item><description>IncidentEscalation: incident escalation</description></item>
        /// <item><description>NotificationSuppression: notification suppression</description></item>
        /// <item><description>IncidentReassignment: incident reassignment</description></item>
        /// <item><description>NoteCreation: note creation</description></item>
        /// <item><description>SeverityChange: severity change</description></item>
        /// <item><description>IncidentReopen: incident reopening</description></item>
        /// <item><description>IncidentClosure: incident closure</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>NotificationSuppression</para>
        /// </summary>
        [NameInMap("changeType")]
        [Validation(Required=false)]
        public string ChangeType { get; set; }

        /// <summary>
        /// <para>The end time of the query time range. Use a millisecond-level UNIX timestamp. The end time is inclusive. If this parameter is omitted, the current server time is used. The maximum query time span is 30 days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1784628693000</para>
        /// </summary>
        [NameInMap("endTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The unique UUID of the incident.</para>
        /// 
        /// <b>Example:</b>
        /// <para>incident-uuid-001</para>
        /// </summary>
        [NameInMap("incidentUuid")]
        [Validation(Required=false)]
        public string IncidentUuid { get; set; }

        /// <summary>
        /// <para>The maximum number of results to return.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. This parameter is optional when you query the first page. To query the next page, pass the nextToken value from the previous response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dGltZWxpbmUtcGFnZS1leGFtcGxl</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Filters the timeline by the contact ID of the operator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>contact-123</para>
        /// </summary>
        [NameInMap("operator")]
        [Validation(Required=false)]
        public string Operator { get; set; }

        /// <summary>
        /// <para>The start time of the query time range. Use a millisecond-level UNIX timestamp. The start time is inclusive. If this parameter is omitted, the time 30 days before the end time is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1784625093000</para>
        /// </summary>
        [NameInMap("startTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>Filters the timeline records by title. Specify the text contained in the title.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testLive</para>
        /// </summary>
        [NameInMap("title")]
        [Validation(Required=false)]
        public string Title { get; set; }

        /// <summary>
        /// <para>Filters the incident timeline by operation source. sys indicates system operations, and user indicates user operations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sys</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The workspace ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-cms-xxxx-cn-hangzhou</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
